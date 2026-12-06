using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Windows.Forms;

namespace VD17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class E003_Delete_Element : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            Transaction trans = new Transaction(doc);
            trans.Start("Delete element");
            List<ElementId> deletedTotal = new List<ElementId>();
            foreach (ElementId elemId in ids)
            {
                
                if (doc.GetElement(elemId) == null)
                {
                    continue;
                }
                ICollection<ElementId> deletedItems = doc.Delete(elemId);
                foreach (ElementId id in deletedItems)
                {
                    deletedTotal.Add(id);
                }
            }
            trans.Commit();
            MessageBox.Show(" Đã xóa " + deletedTotal.Count + "đối tượng, bao gồm cả đối tượng invisible");
            return Result.Succeeded;
        }
    }
}
