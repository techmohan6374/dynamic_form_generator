//using ExcelDataReader;
//using iText.Kernel.Pdf;
//using PuppeteerSharp;
//using PuppeteerSharp.Media;
//using System.Text;
//using static System.Net.Mime.MediaTypeNames;

//class Program
//{
//    static string excel = @"C:\Users\ADMIN\Downloads\Krishnagiri District.xlsx";

//    static string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

//    // SET RANGE HERE
//    static int startRow = 1;
//    static int endRow = 10;
//    //static int endRow = 29495;

//    static async Task Main()
//    {
//        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

//        var rows = ReadExcel();

//        await GeneratePdf(rows);

//        Console.WriteLine("All PDFs Generated Successfully");
//    }

//    static List<ExcelRow> ReadExcel()
//    {
//        List<ExcelRow> list = new();

//        using var stream = File.Open(excel, FileMode.Open, FileAccess.Read);
//        using var reader = ExcelReaderFactory.CreateReader(stream);

//        while (reader.Read())
//        {
//            if (reader.Depth < 1) continue;

//            list.Add(new ExcelRow
//            {
//                DistrictName = reader.GetValue(1)?.ToString(),
//                BlockName = reader.GetValue(2)?.ToString(),
//                NameTamil = reader.GetValue(4)?.ToString(),
//                GuardianName = reader.GetValue(5)?.ToString(),
//                Age = reader.GetValue(6)?.ToString(),
//                AllMergeTextNumber = reader.GetValue(8)?.ToString(),

//                Mark1 = reader.GetValue(9)?.ToString(),
//                Mark2 = reader.GetValue(10)?.ToString(),
//                Mark3 = reader.GetValue(11)?.ToString(),
//                TotalMarks = reader.GetValue(12)?.ToString()
//            });
//        }

//        return list;
//    }

//    static string GenerateHtml(ExcelRow row)
//    {
//        return $@"
//<html>
//<head>

//<style>

//*{{
//margin:0;
//padding:0;
//box-sizing:border-box;
//}}


//@page {{
//size:A4;
//margin:0;
//}}

//body {{
//font-family: Arial, sans-serif;
//font-weight: bold;
//}}

//text-tamil {{
//font-family:'Noto Sans Tamil', Arial;
//}}

//.page {{
//width:210mm;
//height:297mm;
//position:relative;
//}}

//.text {{
//position:absolute;
//font-size:12px;
//}}
//.background {{
//position: absolute;
//width: 100%;
//height: 100%;
//}}


//</style>

//<link href='https://fonts.googleapis.com/css2?family=Noto+Sans+Tamil&display=swap' rel='stylesheet'>

//</head>

//<body>

//<div class='page'>

//<div class='text' style='left:-13px; top:447px;font-size:15px;width:500px;text-align:center;'>
//    {row.AllMergeTextNumber}
//</div>

//<div class='text text-tamil' style='left:220px; top:474px;font-size:15px;width:500px;text-align:center;'>
//    {row.NameTamil}
//</div>

//<div class='text text-tamil' style='left:215px; top:511px;font-size:15px;width:505px;text-align:center;'>
//    {row.GuardianName}
//</div>

//<div class='text' style='left:120px; top:553px;font-size:14px;'>
//    {row.Age}
//</div>

//<div class='text text-tamil' style='left:65px; top:584px;font-size:15px;width:300px;text-align:center;'>
//    {row.BlockName}
//</div>

//<div class='text text-tamil' style='left:465px; top:584px;font-size:15px;width:260px;text-align:center;'>
//    {row.DistrictName}
//</div>

//<div class='text' style='width:145px;text-align:center;left:468px; bottom:341px;font-size:15px;font-weight:bold;'>
//    {row.Mark1}
//</div>

//<div class='text' style='width:145px;text-align:center;left:468px; bottom:307px;font-size:15px;font-weight:bold;'>
//    {row.Mark2}
//</div>

//<div class='text' style='width:145px;text-align:center;left:468px; bottom:272px;font-size:15px;font-weight:bold;'>
//    {row.Mark3}
//</div>

//<div class='text' style='width:145px;text-align:center;left:468px; bottom:236px;font-size:15px;font-weight:bold;'>
//    {row.TotalMarks}
//</div>

//</div>
//</body>
//</html>";
//    }

//    static async Task GeneratePdf(List<ExcelRow> rows)
//    {
//        await new BrowserFetcher().DownloadAsync();

//        var browser = await Puppeteer.LaunchAsync(new LaunchOptions
//        {
//            Headless = true
//        });

//        var page = await browser.NewPageAsync();

//        int batchSize = 2000;

//        int start = startRow;

//        while (start <= endRow && start <= rows.Count)
//        {
//            int end = Math.Min(start + batchSize - 1, endRow);

//            string finalPdf = Path.Combine(desktop, $"{start}_{end}.pdf");

//            PdfWriter writer = new PdfWriter(finalPdf);
//            PdfDocument finalDocument = new PdfDocument(writer);

//            for (int i = start - 1; i < end && i < rows.Count; i++)
//            {
//                var row = rows[i];

//                string html = GenerateHtml(row);

//                await page.SetContentAsync(html);

//                string tempPdf = Path.GetTempFileName();

//                await page.PdfAsync(tempPdf, new PdfOptions
//                {
//                    Format = PaperFormat.A4,
//                    PrintBackground = true
//                });

//                PdfDocument tempDoc = new PdfDocument(new PdfReader(tempPdf));

//                tempDoc.CopyPagesTo(1, tempDoc.GetNumberOfPages(), finalDocument);

//                tempDoc.Close();

//                File.Delete(tempPdf);

//                Console.WriteLine($"Row {i + 1} completed");
//            }

//            finalDocument.Close();

//            Console.WriteLine($"PDF Generated : {start}_{end}.pdf");

//            start += batchSize;
//        }

//        await browser.CloseAsync();
//    }
//}

//class ExcelRow
//{
//    public string? DistrictName { get; set; }
//    public string? BlockName { get; set; }
//    public string? NameTamil { get; set; }
//    public string? GuardianName { get; set; }
//    public string? Age { get; set; }

//    public string? AllMergeTextNumber { get; set; }
//    public string? Mark1 { get; set; }
//    public string? Mark2 { get; set; }
//    public string? Mark3 { get; set; }
//    public string? TotalMarks { get; set; }
//}