using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Windows.Forms;

namespace VD17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class CreateSlabByPoint : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

           
            List<Level> levels = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .OrderBy(l => l.Elevation)
                .ToList();
            Level? level = levels.FirstOrDefault(e => e.Name.Equals("2F"))
                ?? (levels.Count > 1 ? levels[1] : levels.FirstOrDefault());
            if (level == null)
            {
                MessageBox.Show("Model không có Level nào");
                return Result.Failed;
            }

            XYZ point1, point2, point3, point4;
            try
            {
                point1 = uidoc.Selection.PickPoint();
                point2 = uidoc.Selection.PickPoint();
                point3 = uidoc.Selection.PickPoint();
                point4 = uidoc.Selection.PickPoint();
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }

         
            double z = level.Elevation;
            point1 = new XYZ(point1.X, point1.Y, z);
            point2 = new XYZ(point2.X, point2.Y, z);
            point3 = new XYZ(point3.X, point3.Y, z);
            point4 = new XYZ(point4.X, point4.Y, z);

            Line line1 = Line.CreateBound(point1, point2);
            Line line2 = Line.CreateBound(point2, point3);
            Line line3 = Line.CreateBound(point3, point4);
            Line line4 = Line.CreateBound(point4, point1);

            CurveLoop profile = new CurveLoop();
            profile.Append(line1);
            profile.Append(line2);
            profile.Append(line3);
            profile.Append(line4);

            using (Transaction tx = new Transaction(doc))
            {
                tx.Start("Create Sloped Slab");
                ElementId floorTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.FloorType);
                Floor floor = Floor.Create(doc, new List<CurveLoop> { profile }, floorTypeId, level.Id);
                
                floor.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL)?.Set(1);
                tx.Commit();
            }
            return Result.Succeeded;
        }
    }
}
