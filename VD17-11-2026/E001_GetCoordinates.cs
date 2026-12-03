using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System.Text;
using System.Windows.Forms;

namespace VD17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class E001_GetCoordinates : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Selection selElement = uidoc.Selection; //Cần chọn đối tượng trước

            StringBuilder strTemp = new StringBuilder();
            foreach (ElementId eleId in selElement.GetElementIds())
            {
                Element elem = doc.GetElement(eleId);
                if (elem.Category == null)
                {
                    continue;
                }
                strTemp.AppendLine("Đây là đối tượng " + elem.Category.Name);
                if (elem.Category.Name == "Walls" || elem.Category.Name == "Structural Columns" ||
                    elem.Category.Name == "Structural Framing" || elem.Category.Name == "Doors" ||
                    elem.Category.Name == "Windows")
                {
                    strTemp.AppendLine(getCoordinateString(elem));
                }
            }
            MessageBox.Show(strTemp.ToString());
            return Result.Succeeded;
        }

        private string getCoordinateString(Element elem)
        {
            string position = "default";
            LocationPoint? locationPoint = elem.Location as LocationPoint;
            if (locationPoint != null)
            {
                XYZ point = locationPoint.Point;
                position = "Point" + point.ToString();
            }

            LocationCurve? locationCurve = elem.Location as LocationCurve;
            if (locationCurve != null)
            {
                // Dùng Curve thay vì Line để tường cong, dầm cong không bị lỗi
                Curve curve = locationCurve.Curve;
                XYZ startPoint = curve.GetEndPoint(0);
                XYZ endPoint = curve.GetEndPoint(1);
                position = "Start Point:" + startPoint.ToString() + "\nEnd Point" + endPoint.ToString();
            }
            return position;
        }
    }
}
