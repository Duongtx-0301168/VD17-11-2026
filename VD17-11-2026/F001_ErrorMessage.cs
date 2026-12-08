using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace VD17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class F001_ErrorMessage : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            message = "Please check the highlighted elements";
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                Wall? wall = elem as Wall;
                if (wall != null)
                    elements.Insert(elem);
            }
            return Result.Failed;
        }
    }
}
