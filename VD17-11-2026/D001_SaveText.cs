using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Text;
using System.Windows.Forms;

namespace VD17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class D001_SaveText : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;
            string modelPath = doc.PathName;
            if (string.IsNullOrEmpty(modelPath))
            {
                MessageBox.Show("Hãy lưu file Revit trước khi xuất dữ liệu");
                return Result.Cancelled;
            }

            // Result.txt nằm cùng thư mục với file Revit
            string resultPath = Path.Combine(Path.GetDirectoryName(modelPath)!, "Result.txt");
            StreamWriter sw = new StreamWriter(resultPath);

            sw.WriteLine("BaseConstraint\tVolumne\tArea\tLength");
            StringBuilder output = new StringBuilder();
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                Wall? wall = elem as Wall;
                if (wall != null)
                {
                    string condition = findCondition(wall, doc);
                    double volume = findVolume(wall);
                    double area = findArea(wall);
                    double length = findLength(wall);
                    sw.WriteLine(condition + "\t" + volume + "\t" + area + "\t" + length);

                    double lengthM = Math.Round(UnitUtils.ConvertFromInternalUnits(length, UnitTypeId.Meters), 3);
                    double volumeM3 = Math.Round(UnitUtils.ConvertFromInternalUnits(volume, UnitTypeId.CubicMeters), 3);
                    output.AppendLine("Tường " + wall.Id + ": Length = " + lengthM + " m, Volume = " + volumeM3 + " m³");
                }
            }

            sw.WriteLine();
            sw.WriteLine("Loai\tId\tb(mm)\th(mm)");
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                long? categoryId = elem.Category?.Id.Value;
                string loai;
                if (categoryId == (long)BuiltInCategory.OST_StructuralColumns)
                    loai = "Cot";
                else if (categoryId == (long)BuiltInCategory.OST_StructuralFraming)
                    loai = "Dam";
                else
                    continue;

                ElementType? type = doc.GetElement(elem.GetTypeId()) as ElementType;
                sw.WriteLine(loai + "\t" + elem.Id + "\t" + findSize(type, "b") + "\t" + findSize(type, "h"));
            }
            sw.Close();
            MessageBox.Show("Đã lưu file dữ liệu của tường thành công\r\n\r\n" + output.ToString());
            return Result.Succeeded;
        }

        // Tiết diện tròn hoặc thép hình có thể không có tham số b, h
        private string findSize(ElementType? type, string name)
        {
            Parameter? para = type?.LookupParameter(name);
            if (para == null)
                return "-";
            return Math.Round(UnitUtils.ConvertFromInternalUnits(para.AsDouble(), UnitTypeId.Millimeters), 2).ToString();
        }

        private double findVolume(Element elem)
        {
            // Tường kính (Curtain Wall) không có tham số Volume
            return elem.LookupParameter("Volume")?.AsDouble() ?? 0.0;
        }

        private string findCondition(Element elem, Document doc)
        {
            return doc.GetElement(elem.LookupParameter("Base Constraint").AsElementId()).Name;
        }

        private double findArea(Element elem)
        {
            return elem.LookupParameter("Area")?.AsDouble() ?? 0.0;
        }

        private double findLength(Element elem)
        {
            return elem.LookupParameter("Length")?.AsDouble() ?? 0.0;
        }
    }
}
