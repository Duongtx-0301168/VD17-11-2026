using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Globalization;
using System.Windows.Forms;

namespace VD17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class F001_WallPosition : IExternalCommand
    {
        private static readonly string[] ParameterNames =
        {
            "ElementID",
            "position_X1", "position_Y1", "position_Z1",
            "position_X2", "position_Y2", "position_Z2"
        };

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // Có chọn tường thì ghi cho tường đã chọn, không chọn gì thì ghi cho tất cả tường
            List<Wall> walls = uidoc.Selection.GetElementIds()
                .Select(id => doc.GetElement(id))
                .OfType<Wall>()
                .ToList();
            if (walls.Count == 0)
            {
                walls = new FilteredElementCollector(doc).OfClass(typeof(Wall)).Cast<Wall>().ToList();
            }
            if (walls.Count == 0)
            {
                MessageBox.Show("Model không có tường nào");
                return Result.Cancelled;
            }

            int count = 0;
            using (Transaction trans = new Transaction(doc))
            {
                trans.Start("Ghi toa do tuong");
                AddTextParameters(doc);
                doc.Regenerate();

                foreach (Wall wall in walls)
                {
                    LocationCurve? location = wall.Location as LocationCurve;
                    if (location == null)
                    {
                        continue;
                    }
                    XYZ start = location.Curve.GetEndPoint(0);
                    XYZ end = location.Curve.GetEndPoint(1);

                    string[] values =
                    {
                        wall.Id.ToString(),
                        ToText(start.X), ToText(start.Y), ToText(start.Z),
                        ToText(end.X), ToText(end.Y), ToText(end.Z)
                    };
                    for (int i = 0; i < ParameterNames.Length; i++)
                    {
                        wall.LookupParameter(ParameterNames[i])?.Set(values[i]);
                    }
                    count++;
                }
                trans.Commit();
            }

            MessageBox.Show("Đã ghi ElementID và tọa độ cho " + count + " tường");
            return Result.Succeeded;
        }

        
        private static string ToText(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // Tạo các tham số Text (instance) cho tường nếu model chưa có
        private static void AddTextParameters(Document doc)
        {
            Category wallCategory = Category.GetCategory(doc, BuiltInCategory.OST_Walls);

            HashSet<string> existing = new HashSet<string>();
            DefinitionBindingMapIterator iterator = doc.ParameterBindings.ForwardIterator();
            while (iterator.MoveNext())
            {
                if (iterator.Current is ElementBinding binding && binding.Categories.Contains(wallCategory))
                {
                    existing.Add(iterator.Key.Name);
                }
            }
            List<string> missing = ParameterNames.Where(name => !existing.Contains(name)).ToList();
            if (missing.Count == 0)
            {
                return;
            }

            var app = doc.Application;
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WallPositionParameter.txt");
            if (!File.Exists(path))
            {
                File.Create(path).Close();
            }

            
            string oldPath = app.SharedParametersFilename;
            try
            {
                app.SharedParametersFilename = path;
                DefinitionFile defFile = app.OpenSharedParameterFile();
                DefinitionGroup group = defFile.Groups.get_Item("Revit API Course")
                    ?? defFile.Groups.Create("Revit API Course");

                CategorySet categories = app.Create.NewCategorySet();
                categories.Insert(wallCategory);
                InstanceBinding instanceBinding = app.Create.NewInstanceBinding(categories);

                foreach (string name in missing)
                {
                    Definition definition = group.Definitions.get_Item(name)
                        ?? group.Definitions.Create(new ExternalDefinitionCreationOptions(name, SpecTypeId.String.Text));
                    doc.ParameterBindings.Insert(definition, instanceBinding, GroupTypeId.Text);
                }
            }
            finally
            {
                app.SharedParametersFilename = oldPath;
            }
        }
    }
}
