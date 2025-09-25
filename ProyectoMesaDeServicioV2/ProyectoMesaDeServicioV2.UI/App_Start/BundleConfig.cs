using System.Web;
using System.Web.Optimization;

namespace ProyectoMesaDeServicioV2.UI
{
    public class BundleConfig
    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/dataTable").Include(
                   "~/Scripts/DataTable/jquery.dataTables.js"));

            // Utilice la versión de desarrollo de Modernizr para desarrollar y obtener información. De este modo, estará
            // para la producción, use la herramienta de compilación disponible en https://modernizr.com para seleccionar solo las pruebas que necesite.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.min.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));
            bundles.Add(new StyleBundle("~/Content/jqupload-styles").Include(
               "~/node_modules/blueimp-gallery/css/blueimp-gallery.css",
               "~/node_modules/blueimp-file-upload/css/jquery.fileupload.css",
               "~/node_modules/blueimp-file-upload/css/jquery.fileupload-ui.css"
               ));

            bundles.Add(new ScriptBundle("~/bundles/jqupload").Include(
                "~/node_modules/blueimp-file-upload/js/vendor/jquery.ui.widget.js",
                "~/node_modules/blueimp-tmpl/js/tmpl.js",
                "~/node_modules/blueimp-load-image/js/load-image.all.min.js",
                "~/node_modules/blueimp-canvas-to-blob/js/canvas-to-blob.js",
                "~/node_modules/blueimp-gallery/js/blueimp-gallery.js",
                "~/node_modules/blueimp-gallery/js/jquery.blueimp-gallery.js",
                "~/node_modules/blueimp-file-upload/js/jquery.iframe-transport.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload-process.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload-image.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload-audio.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload-video.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload-validate.js",
                "~/node_modules/blueimp-file-upload/js/jquery.fileupload-ui.js",
                "~/Scripts/jqupload.main.js"
                ));

        }
    }
}
