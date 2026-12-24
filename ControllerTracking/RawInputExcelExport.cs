using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Writes recorded raw input to an Excel workbook with one sheet per controller.
    /// </summary>
    internal static class RawInputExcelExport
    {
        private const string SpreadsheetNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string RelationshipNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string PackageNs = "http://schemas.openxmlformats.org/package/2006";
        private const string ContentTypePrefix = "application/vnd.openxmlformats-officedocument.spreadsheetml";
        private const string XmlHeader = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>""";
        private const int MaxSheetNameLength = 31;

        /// <summary>
        /// Writes the workbook. An existing file is replaced only once the new one is complete.
        /// </summary>
        public static void Write(string path, IReadOnlyList<RawInputSnapshot> recordings)
        {
            var tempPath = path + ".tmp";
            try
            {
                using (var file = File.Create(tempPath))
                    Write(file, recordings);
                File.Move(tempPath, path, overwrite: true);
            }
            catch
            {
                File.Delete(tempPath);
                throw;
            }
        }

        private static void Write(Stream stream, IReadOnlyList<RawInputSnapshot> recordings)
        {
            using var zip = new ZipArchive(stream, ZipArchiveMode.Create);
            var names = GetSheetNames(recordings);
            var ids = Enumerable.Range(1, recordings.Count).ToArray();

            WriteEntry(zip, "[Content_Types].xml",
                $"""<Types xmlns="{PackageNs}/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="{ContentTypePrefix}.sheet.main+xml"/><Override PartName="/xl/styles.xml" ContentType="{ContentTypePrefix}.styles+xml"/>""" +
                string.Concat(ids.Select(id => $"""<Override PartName="/xl/worksheets/sheet{id}.xml" ContentType="{ContentTypePrefix}.worksheet+xml"/>""")) +
                "</Types>");
            WriteEntry(zip, "_rels/.rels",
                $"""<Relationships xmlns="{PackageNs}/relationships"><Relationship Id="rId1" Type="{RelationshipNs}/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
            WriteEntry(zip, "xl/workbook.xml",
                $"""<workbook xmlns="{SpreadsheetNs}" xmlns:r="{RelationshipNs}"><sheets>""" +
                string.Concat(ids.Select(id => $"""<sheet name="{SecurityElement.Escape(names[id - 1])}" sheetId="{id}" r:id="rId{id}"/>""")) +
                "</sheets></workbook>");
            WriteEntry(zip, "xl/_rels/workbook.xml.rels",
                $"""<Relationships xmlns="{PackageNs}/relationships">""" +
                string.Concat(ids.Select(id => $"""<Relationship Id="rId{id}" Type="{RelationshipNs}/worksheet" Target="worksheets/sheet{id}.xml"/>""")) +
                $"""<Relationship Id="rId{ids.Length + 1}" Type="{RelationshipNs}/styles" Target="styles.xml"/></Relationships>""");
            // Cell style 1 is a date and time with milliseconds.
            WriteEntry(zip, "xl/styles.xml",
                $"""<styleSheet xmlns="{SpreadsheetNs}"><numFmts count="1"><numFmt numFmtId="164" formatCode="yyyy\-mm\-dd\ hh:mm:ss.000"/></numFmts><fonts count="1"><font><sz val="11"/><name val="Calibri"/></font></fonts><fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills><borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders><cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs><cellXfs count="2"><xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/><xf numFmtId="164" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/></cellXfs><cellStyles count="1"><cellStyle name="Normal" xfId="0" builtinId="0"/></cellStyles></styleSheet>""");

            foreach (int id in ids)
            {
                using var writer = OpenEntry(zip, $"xl/worksheets/sheet{id}.xml");
                WriteSheet(writer, recordings[id - 1]);
            }
        }

        private static void WriteSheet(StreamWriter writer, RawInputSnapshot recording)
        {
            writer.Write($"""<worksheet xmlns="{SpreadsheetNs}"><sheetViews><sheetView workbookViewId="0"><pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews><cols><col min="1" max="1" width="24" customWidth="1"/><col min="2" max="{2 + recording.Axes.Count}" width="14" customWidth="1"/></cols><sheetData>""");

            string[] headers = ["Time", "Seconds", .. recording.Axes.Select(i => $"{RawInputRecording.AnalogAxes[i]} (%)")];
            writer.Write("""<row r="1">""");
            for (int i = 0; i < headers.Length; i++)
                writer.Write($"""<c r="{Column(i)}1" t="inlineStr"><is><t>{headers[i]}</t></is></c>""");
            writer.Write("</row>");

            int row = 1;
            TimeSpan? firstTime = null;
            foreach (var sample in recording.Samples)
            {
                row++;
                firstTime ??= sample.Time;
                var time = (recording.StartTime + sample.Time).ToOADate();
                var seconds = (sample.Time - firstTime.Value).TotalSeconds;
                writer.Write(string.Create(CultureInfo.InvariantCulture,
                    $"""<row r="{row}"><c r="A{row}" s="1"><v>{time:F9}</v></c><c r="B{row}"><v>{seconds:0.###}</v></c>"""));
                for (int i = 0; i < recording.Axes.Count; i++)
                {
                    float value = sample.Values[recording.Axes[i]] * 100;
                    writer.Write(string.Create(CultureInfo.InvariantCulture,
                        $"""<c r="{Column(i + 2)}{row}"><v>{value:0.##}</v></c>"""));
                }
                writer.Write("</row>");
            }
            writer.Write("</sheetData></worksheet>");
        }

        private static char Column(int index) => (char)('A' + index);

        /// <summary>
        /// Derives unique sheet names that satisfy Excel's naming rules from the controller names.
        /// </summary>
        private static IReadOnlyList<string> GetSheetNames(IReadOnlyList<RawInputSnapshot> recordings)
        {
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var names = new List<string>();
            foreach (var recording in recordings)
            {
                var clean = string.Concat(recording.ControllerName.Select(c => @"[]:*?/\'".Contains(c) || char.IsControl(c) ? ' ' : c)).Trim();
                if (clean.Length == 0)
                    clean = "Controller";
                var name = Shorten(clean, MaxSheetNameLength);
                for (int i = 2; !used.Add(name); i++)
                {
                    var suffix = $" ({i})";
                    name = Shorten(clean, MaxSheetNameLength - suffix.Length) + suffix;
                }
                names.Add(name);
            }
            return names;
        }

        private static string Shorten(string text, int length) => text.Length <= length ? text : text[..length];

        private static StreamWriter OpenEntry(ZipArchive zip, string name)
        {
            var writer = new StreamWriter(zip.CreateEntry(name, CompressionLevel.Fastest).Open(), new UTF8Encoding(false));
            writer.Write(XmlHeader);
            return writer;
        }

        private static void WriteEntry(ZipArchive zip, string name, string xml)
        {
            using var writer = OpenEntry(zip, name);
            writer.Write(xml);
        }
    }
}
