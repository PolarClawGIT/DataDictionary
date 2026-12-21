using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.Resource.Enumerations;
using Toolbox.Threading;

namespace DataDictionary.Main.Controls
{
    static class FileDialogExtension
    {
        /// <summary>
        /// Displays a file dialog and opens the selected file relative to the initial directory.
        /// </summary>
        /// <param name="dialog">The file dialog to reset and display.</param>
        /// <param name="directory">The directory value that supplies the initial directory.</param>
        /// <param name="file">The file value to update with the selected file name and open.</param>
        /// <returns>The work items produced by opening the selected file.</returns>
        public static IReadOnlyList<WorkItem> OpenFile(this OpenFileDialog dialog, IDirectoryValue directory, IFileValue file)
        {   // CoPilot generated comment block.
            List<WorkItem> work = new List<WorkItem>();
            dialog.Reset();

            FileInfo fileInfo = new FileInfo(Path.Combine(directory.InitialDirectory, file.FileName));

            if (dialog.ShowDialog(directory, file) is DialogResult.OK)
            {
                file.FileName = Path.GetRelativePath(directory.InitialDirectory, dialog.FileName);

                fileInfo = new FileInfo(Path.Combine(directory.InitialDirectory, file.FileName));
                work.AddRange(file.Open(fileInfo));
            }

            return work;
        }

        /// <summary>
        /// Displays a file dialog and saves the selected file relative to the initial directory.
        /// </summary>
        /// <param name="dialog">The file dialog to reset and display.</param>
        /// <param name="directory">The directory value that supplies the initial directory.</param>
        /// <param name="file">The file value to update with the selected file name and saved.</param>
        /// <returns>The work items produced by saving the selected file.</returns>
        public static IReadOnlyList<WorkItem> SaveFile(this SaveFileDialog dialog, IDirectoryValue directory, IFileValue file)
        {   // CoPilot generated base comment block.
            List<WorkItem> work = new List<WorkItem>();
            dialog.Reset();

            FileInfo fileInfo = new FileInfo(Path.Combine(directory.InitialDirectory, file.FileName));

            if (dialog.ShowDialog(directory, file) is DialogResult.OK)
            {
                file.FileName = Path.GetRelativePath(directory.InitialDirectory, dialog.FileName);

                fileInfo = new FileInfo(Path.Combine(directory.InitialDirectory, file.FileName));
                work.AddRange(file.Save(fileInfo));
                work.AddRange(file.Open(fileInfo));
            }

            return work;
        }

        /// <summary>
        /// Prompts for a file name using a File Dialog.
        /// </summary>
        /// <param name="dialog"></param>
        /// <param name="directory"></param>
        /// <param name="file"></param>
        /// <remarks>
        /// Displays the dialog and then sets the FileName to the selected value.
        /// The code does not OPEN the file just returns and updates the FileName.
        /// </remarks>
        public static void SelectFile(this OpenFileDialog dialog, IDirectoryValue directory, IFileValue file)
        {   // The Button will still read Open, but all it does is updates the FileName.
            // Changing the text on the button would require extensive coding into the Windows API.
            dialog.Reset();
            dialog.Title = "Select file (does not OPEN)";
            dialog.CheckFileExists = false;

            if (dialog.ShowDialog(directory, file) is DialogResult.OK)
            {
                if (String.IsNullOrWhiteSpace(directory.InitialDirectory))
                { file.FileName = dialog.FileName; }
                else
                { file.FileName = Path.GetRelativePath(directory.InitialDirectory, dialog.FileName); }
            }
        }

        /// <summary>
        /// ShowDialog that accepts IDirectoryValue and IFileValue.
        /// </summary>
        /// <param name="dialog"></param>
        /// <param name="directory"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        static DialogResult ShowDialog(this FileDialog dialog, IDirectoryValue directory, IFileValue file)
        {
            List<(String DisplayName, String Extension)> extensions = file.FileFormats.
                Select(s => s.GetEnumeration()).
                SelectMany(s => s.Extensions, (p, c) =>
                {
                    return (p.DisplayName, Extension: c);
                }).ToList();

            dialog.InitialDirectory = Path.Combine(directory.InitialDirectory, Path.GetDirectoryName(file.FileName) ?? String.Empty);
            dialog.Filter = String.Join('|', extensions.Select(s =>
            {
                if (String.IsNullOrWhiteSpace(s.Extension))
                { return String.Format("{0}|*.*", s.DisplayName); }
                else
                { return String.Format("{0} ({1})|*.{1}", s.DisplayName, s.Extension); }
            }));

            dialog.FileName = Path.GetFileName(file.FileName);
            dialog.FilterIndex = extensions.FindIndex(w => w.Extension == Path.GetExtension(file.FileName).TrimStart('.')) + 1;

            return dialog.ShowDialog();
        }
    }
}
