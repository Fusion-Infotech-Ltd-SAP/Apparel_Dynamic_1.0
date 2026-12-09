using SAPbouiCOM.Framework;
using System;
using Apparel_Dynamic_1._0.Helper;

namespace Apparel_Dynamic_1._0.Resources.Common
{
    [FormAttribute("Apparel_Dynamic_1._0.Resources.Common.DynamicCFL",
        "Resources/Common/DynamicCFL.b1f")]
    class DynamicCFL : UserFormBase
    {
        private const string FormUID = "FIL_FRM_DYNCFL";
        private SAPbouiCOM.EditText ETSEARCH;
        private SAPbouiCOM.Grid GRDLIST;
        private SAPbouiCOM.Button BTNSEARCH, BTNCHOS, BTNCNCL;
        private string query, valueColumn;
        private Action<string> onChoose;

        public DynamicCFL() { }

        public override void OnInitializeComponent()
        {
            ETSEARCH = (SAPbouiCOM.EditText)GetItem("ETSEARCH").Specific;
            GRDLIST = (SAPbouiCOM.Grid)GetItem("GRDLIST").Specific;
            BTNSEARCH = (SAPbouiCOM.Button)GetItem("BTNSEARCH").Specific;
            BTNCHOS = (SAPbouiCOM.Button)GetItem("BTNCHOS").Specific;
            BTNCNCL = (SAPbouiCOM.Button)GetItem("BTNCNCL").Specific;

            BTNSEARCH.PressedAfter += BTNSEARCH_PressedAfter;
            BTNCHOS.PressedAfter += BTNCHOS_PressedAfter;
            BTNCNCL.PressedAfter += BTNCNCL_PressedAfter;
            GRDLIST.DoubleClickAfter += GRDLIST_DoubleClickAfter;

            // Search is local to this form, not a database field.
            UIAPIRawForm.DataSources.UserDataSources.Add(
                "UDSEARCH", SAPbouiCOM.BoDataType.dt_SHORT_TEXT, 254);
            ETSEARCH.DataBind.SetBound(true, "", "UDSEARCH");
        }

        public override void OnInitializeFormEvents() { }

        // Open with a trusted, developer-defined SELECT query.
        // Only one selector may be open at a time.
        public static void Open(string query, string valueColumn,
            string title, Action<string> onChoose)
        {
            DynamicCFL selector = null;
            try
            {
                if (string.IsNullOrWhiteSpace(query) ||
                    string.IsNullOrWhiteSpace(valueColumn) || onChoose == null)
                    throw new ArgumentException("Query, return column and callback are required.");

                SAPbouiCOM.Form existing = null;
                try { existing = Application.SBO_Application.Forms.Item(FormUID); }
                catch (System.Runtime.InteropServices.COMException) { }
                if (existing != null)
                {
                    existing.Select();
                    Global.GFunc.ShowWarning("Complete or cancel the open selection first.");
                    return;
                }

                selector = new DynamicCFL();
                selector.query = query;
                selector.valueColumn = valueColumn;
                selector.onChoose = onChoose;
                selector.UIAPIRawForm.Title = string.IsNullOrWhiteSpace(title)
                    ? "List of Values" : title;
                selector.LoadValues("");
                selector.Show();
            }
            catch (Exception ex)
            {
                if (selector != null)
                {
                    try { selector.UIAPIRawForm.Close(); } catch { }
                }
                Global.GFunc.ShowError($"Dynamic CFL Open Error: {ex.Message}");
            }
        }

        // Convenience overload for a DB-bound matrix cell (1-based row).
        public static void OpenForMatrix(string parentUID, string matrixUID,
            string columnUID, int row, string query, string valueColumn, string title)
        {
            try
            {
                SAPbouiCOM.Form parent = Application.SBO_Application.Forms.Item(parentUID);
                EnsureEditable(parent);
                SAPbouiCOM.Matrix matrix = (SAPbouiCOM.Matrix)parent.Items.Item(matrixUID).Specific;
                if (row < 1 || row > matrix.RowCount)
                    throw new ArgumentException("Invalid matrix row.");
                int originalRowCount = matrix.RowCount;
                string originalValue = ReadCell(matrix, columnUID, row);
                string originalDocument = ReadDocumentKey(parent);
                Open(query, valueColumn, title, value =>
                {
                    SAPbouiCOM.Form target = Application.SBO_Application.Forms.Item(parentUID);
                    EnsureEditable(target);
                    SAPbouiCOM.Matrix targetMatrix = (SAPbouiCOM.Matrix)target.Items.Item(matrixUID).Specific;
                    if (targetMatrix.RowCount != originalRowCount || row > targetMatrix.RowCount ||
                        ReadDocumentKey(target) != originalDocument ||
                        ReadCell(targetMatrix, columnUID, row) != originalValue)
                        throw new InvalidOperationException("The parent document or row changed. Reopen the selection.");

                    // EditText is recommended. ComboBox requires the value to exist in ValidValues.
                    object cell = targetMatrix.Columns.Item(columnUID).Cells.Item(row).Specific;
                    if (cell is SAPbouiCOM.ComboBox combo)
                        combo.Select(value, SAPbouiCOM.BoSearchKey.psk_ByValue);
                    else
                        targetMatrix.SetCellWithoutValidation(row, columnUID, value);

                    targetMatrix.FlushToDataSource();
                    if (target.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                        target.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
                });
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Dynamic CFL Matrix Error: {ex.Message}");
            }
        }

        private static void EnsureEditable(SAPbouiCOM.Form form)
        {
            if (form.Mode != SAPbouiCOM.BoFormMode.fm_ADD_MODE &&
                form.Mode != SAPbouiCOM.BoFormMode.fm_OK_MODE &&
                form.Mode != SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
                throw new InvalidOperationException("Selection is unavailable in the current form mode.");
        }

        private static string ReadCell(SAPbouiCOM.Matrix matrix, string column, int row)
        {
            object cell = matrix.Columns.Item(column).Cells.Item(row).Specific;
            if (cell is SAPbouiCOM.ComboBox combo)
                return combo.Selected == null ? "" : combo.Selected.Value.Trim();
            if (cell is SAPbouiCOM.EditText edit)
                return edit.Value.Trim();
            throw new InvalidOperationException("Target column must be EditText or ComboBox.");
        }

        private static string ReadDocumentKey(SAPbouiCOM.Form form)
        {
            // Procurement Costing has ETDOCTRY; other forms may not.
            for (int i = 0; i < form.Items.Count; i++)
            {
                SAPbouiCOM.Item item = form.Items.Item(i);
                if (item.UniqueID == "ETDOCTRY")
                    return ((SAPbouiCOM.EditText)item.Specific).Value.Trim();
            }
            return "";
        }

        private void LoadValues(string search)
        {
            SAPbouiCOM.Form form = (SAPbouiCOM.Form)UIAPIRawForm;
            form.Freeze(true);
            try
            {
                SAPbouiCOM.DataTable dt = form.DataSources.DataTables.Item("DT_CFL");
                dt.ExecuteQuery(query);
                // Validate the return column even if the query returns no records.
                dt.Columns.Item(valueColumn);
                GRDLIST.Rows.SelectedRows.Clear();
                for (int row = dt.Rows.Count - 1; row >= 0; row--)
                {
                    string value = Convert.ToString(dt.GetValue(valueColumn, row)).Trim();
                    bool match = string.IsNullOrEmpty(search);
                    for (int col = 0; !match && col < dt.Columns.Count; col++)
                    {
                        string text = Convert.ToString(dt.GetValue(col, row));
                        match = text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                    }
                    // SAP may return one blank row for an empty query result.
                    if (string.IsNullOrWhiteSpace(value) || !match)
                        dt.Rows.Remove(row);
                }
                GRDLIST.DataTable = dt;
                GRDLIST.SelectionMode = SAPbouiCOM.BoMatrixSelect.ms_Single;
                for (int i = 0; i < GRDLIST.Columns.Count; i++)
                    GRDLIST.Columns.Item(i).Editable = false;
                GRDLIST.AutoResizeColumns();
            }
            finally { form.Freeze(false); }
        }

        private void BTNSEARCH_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try { LoadValues(ETSEARCH.Value.Trim()); }
            catch (Exception ex) { Global.GFunc.ShowError($"Dynamic CFL Search Error: {ex.Message}"); }
        }

        private void BTNCHOS_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (GRDLIST.Rows.SelectedRows.Count == 0)
                {
                    Global.GFunc.ShowWarning("Please select a row first.");
                    return;
                }
                ChooseRow(GRDLIST.Rows.SelectedRows.Item(0, SAPbouiCOM.BoOrderType.ot_SelectionOrder));
            }
            catch (Exception ex) { Global.GFunc.ShowError($"Dynamic CFL Selection Error: {ex.Message}"); }
        }

        private void GRDLIST_DoubleClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try { if (pVal.Row >= 0) ChooseRow(pVal.Row); }
            catch (Exception ex) { Global.GFunc.ShowError($"Dynamic CFL Selection Error: {ex.Message}"); }
        }

        private void ChooseRow(int gridRow)
        {
            if (gridRow < 0 || gridRow >= GRDLIST.Rows.Count) return;
            int dataRow = GRDLIST.GetDataTableRowIndex(gridRow);
            if (dataRow < 0 || dataRow >= GRDLIST.DataTable.Rows.Count) return;
            string value = Convert.ToString(GRDLIST.DataTable.GetValue(valueColumn, dataRow)).Trim();
            if (string.IsNullOrWhiteSpace(value)) return;
            onChoose(value);
            UIAPIRawForm.Close();
        }

        private void BTNCNCL_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            UIAPIRawForm.Close();
        }
    }
}
