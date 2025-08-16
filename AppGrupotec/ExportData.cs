#region Namespaces
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Data.OleDb;
using System.Data;
using System.Drawing;



#endregion

namespace AppGrupotec
{
    [Transaction(TransactionMode.Manual)]
    public class ExportData : IExternalCommand
    {
        public Result Execute(
          ExternalCommandData commandData,
          ref string message,
          ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Application app = uiapp.Application;
            Document doc = uidoc.Document;

            // Access current selection
            
            Selection sel = uidoc.Selection;

            // Ruta a la base de datos Access
            string dbPath = @"C:\Users\Mila\Documents\MiPrimeraDatabase.accdb";

            string connString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";
            // Retrieve elements from database

            // Obtener datos de Revit
            var familias = new FilteredElementCollector(doc)
                .OfClass(typeof(Family))
                .Cast<Family>()
                .Select(f => f.Name)
                .Distinct()
                .ToList();

            var subproyectos = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements()
                .Select(e => e.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM))
                .Where(p => p != null && p.HasValue)
                .Select(p => p.AsString())
                .Distinct()
                .ToList();

            var vistas = new FilteredElementCollector(doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate)
                .Select(v => v.Name)
                .Distinct()
                .ToList();

            
            // Mostrar la información en una ventana de resultados
            TaskDialog.Show("Resumen",
                $"Familias: {familias.Count}\n" +
                $"Subproyectos: {subproyectos.Count}\n" +
                $"Vistas: {vistas.Count}");

            //FilteredElementCollector col
            //  = new FilteredElementCollector(doc)
            //   .WhereElementIsNotElementType()
            //    .OfCategory(BuiltInCategory.INVALID)
            //    .OfClass(typeof(Wall));

            
            try
            {
                ConnectionAccess con = new ConnectionAccess();
                DataTable dt = con.dtCaragarProyects();

                // Convertir DataTable a string
                string info = "";
                foreach (DataRow row in dt.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        info += item.ToString() + "\t";
                    }
                    info += Environment.NewLine;
                }

                TaskDialog.Show("Información", info);
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", ex.ToString());
            }
            
            

            return Result.Succeeded;
        }

        
}
}
