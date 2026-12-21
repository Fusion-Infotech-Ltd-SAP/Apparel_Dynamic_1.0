using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Apparel_Dynamic_1._0.Helper;
using System.Globalization;

namespace Apparel_Dynamic_1._0.Resources.Transaction
{
    [FormAttribute("Apparel_Dynamic_1._0.Resources.Transaction.SizeColorApplicable", "Resources/Transaction/SizeColorApplicable.b1f")]
    class SizeColorApplicable : UserFormBase
    {
        public SizeColorApplicable()
        {
        }

        private SAPbouiCOM.Button BTNSAVE, BTNCNCEL;
        private SAPbouiCOM.Button Button1;
        private SAPbouiCOM.StaticText STITMCOD, STPSTION;
        private SAPbouiCOM.EditText ETITMCOD, ETPSTION;
        private SAPbouiCOM.Grid GRDSCLSZ;


        private string _parentFormUID;
        private int _parentRow;
        private string _itemCode;
        private string _position;
        private string _applicability;
        private int _draftDocEntry;
        private string _version;
        private string _parentLineId;
        private static readonly Dictionary<string, string> _openSubForms = new Dictionary<string, string>();

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.BTNSAVE = ((SAPbouiCOM.Button)(this.GetItem("BTNSAVE").Specific));
            this.BTNSAVE.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNSAVE_PressedAfter);
            this.BTNCNCEL = ((SAPbouiCOM.Button)(this.GetItem("BTNCNCEL").Specific));
            this.BTNCNCEL.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNCNCEL_PressedAfter);
            this.STITMCOD = ((SAPbouiCOM.StaticText)(this.GetItem("STITMCOD").Specific));
            this.ETITMCOD = ((SAPbouiCOM.EditText)(this.GetItem("ETITMCOD").Specific));
            this.GRDSCLSZ = ((SAPbouiCOM.Grid)(this.GetItem("GRDSCLSZ").Specific));
            this.GRDSCLSZ.ChooseFromListAfter += new SAPbouiCOM._IGridEvents_ChooseFromListAfterEventHandler(this.GRDSCLSZ_ChooseFromListAfter);
            this.GRDSCLSZ.ChooseFromListBefore += new SAPbouiCOM._IGridEvents_ChooseFromListBeforeEventHandler(this.GRDSCLSZ_ChooseFromListBefore);
            this.STPSTION = ((SAPbouiCOM.StaticText)(this.GetItem("STPSTION").Specific));
            this.ETPSTION = ((SAPbouiCOM.EditText)(this.GetItem("ETPSTION").Specific));
            this.OnCustomInitialize();

        }



        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>
        public override void OnInitializeFormEvents()
        {
        }

        private void OnCustomInitialize()
        {

        }
        //_____________________________________________________Button Preesed ____________________________________________
        private void BTNSAVE_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oParentForm = null;
            bool frozen = false;

            try
            {
                List<decimal> quantities = ValidateGridQuantities();
                decimal totalQuantity = quantities.Sum();

                oParentForm = Application.SBO_Application.Forms.Item(_parentFormUID);

                if (oParentForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE ||
                    oParentForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    throw new Exception("Procurement Costing is not in an editable mode.");

                oParentForm.Freeze(true);
                frozen = true;

                SAPbouiCOM.Matrix oTrimsMatrix = (SAPbouiCOM.Matrix)oParentForm.Items.Item("MTXTRMS").Specific;
                SAPbouiCOM.Matrix oTargetMatrix = (SAPbouiCOM.Matrix)oParentForm.Items.Item("MTXTMTRM").Specific;

                oTrimsMatrix.FlushToDataSource();
                oTargetMatrix.FlushToDataSource();

                SAPbouiCOM.DBDataSource oTrimsDS = oParentForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTA");
                SAPbouiCOM.DBDataSource oDetailsDS = oParentForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTASC");

                int parentIndex = _parentRow - 1;

                if (parentIndex < 0 || parentIndex >= oTrimsDS.Size)
                    throw new Exception("Unable to identify the selected Trims row.");

                string currentLineId = oTrimsDS.GetValue("LineId", parentIndex).Trim();
                string currentItemCode = ((SAPbouiCOM.EditText)oTrimsMatrix.Columns.Item("CLITMCOD").Cells.Item(_parentRow).Specific).Value.Trim();
                string currentPosition = ((SAPbouiCOM.EditText)oTrimsMatrix.Columns.Item("CLPOSTN").Cells.Item(_parentRow).Specific).Value.Trim();
                SAPbouiCOM.ComboBox oApplicability = (SAPbouiCOM.ComboBox)oTrimsMatrix.Columns.Item("CLSZCLAP").Cells.Item(_parentRow).Specific;
                string currentApplicability = oApplicability.Selected == null ? "" : oApplicability.Selected.Value.Trim();

                if (currentLineId != _parentLineId ||
                    currentItemCode != _itemCode ||
                    currentPosition != _position ||
                    currentApplicability != _applicability)
                    throw new Exception("The parent Item Code, Position, or Applicability has changed. Please close and reopen the Size/Color form.");

                // Remove only the previous details belonging to this parent line and version.
                for (int i = oDetailsDS.Size - 1; i >= 0; i--)
                {
                    string baseLine = oDetailsDS.GetValue("U_BASELINE", i).Trim();
                    string version = oDetailsDS.GetValue("U_VERSION", i).Trim();
                    string itemCode = oDetailsDS.GetValue("U_ITEMCODE", i).Trim();
                    string position = oDetailsDS.GetValue("U_POSITION", i).Trim();

                    if (baseLine == _parentLineId &&
                        IsSameVersion(version) &&
                        string.Equals(itemCode, _itemCode, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(position, _position, StringComparison.OrdinalIgnoreCase))
                    {
                        oDetailsDS.RemoveRecord(i);
                    }
                }

                RemoveEmptyDetailRows(oDetailsDS);

                int nextLineId = GetNextLineId(oDetailsDS);
                SAPbouiCOM.DataTable oDataTable = GRDSCLSZ.DataTable;

                for (int i = 0; i < oDataTable.Rows.Count; i++)
                {
                    int newRow = oDetailsDS.Size;
                    oDetailsDS.InsertRecord(newRow);

                    oDetailsDS.SetValue("LineId", newRow, nextLineId.ToString());
                    oDetailsDS.SetValue("U_CLCODE", newRow, Convert.ToString(oDataTable.GetValue("Color Code", i)).Trim());
                    oDetailsDS.SetValue("U_CLNAME", newRow, Convert.ToString(oDataTable.GetValue("Color Name", i)).Trim());
                    oDetailsDS.SetValue("U_SIZECODE", newRow, Convert.ToString(oDataTable.GetValue("FG Size Code", i)).Trim());
                    oDetailsDS.SetValue("U_SIZENAME", newRow, Convert.ToString(oDataTable.GetValue("FG Size Name", i)).Trim());
                    oDetailsDS.SetValue("U_RMCLCODE", newRow, Convert.ToString(oDataTable.GetValue("RM Color Code", i)).Trim());
                    oDetailsDS.SetValue("U_RMCLNAME", newRow, Convert.ToString(oDataTable.GetValue("RM Color Name", i)).Trim());
                    oDetailsDS.SetValue("U_MATLSIZE", newRow, Convert.ToString(oDataTable.GetValue("Material Size", i)).Trim());
                    oDetailsDS.SetValue("U_QUANTITY", newRow, quantities[i].ToString(CultureInfo.InvariantCulture));
                    oDetailsDS.SetValue("U_ITEMCODE", newRow, _itemCode);
                    oDetailsDS.SetValue("U_POSITION", newRow, _position);
                    oDetailsDS.SetValue("U_ITMLINEID", newRow, (i + 1).ToString());
                    oDetailsDS.SetValue("U_BASELINE", newRow, _parentLineId);
                    oDetailsDS.SetValue("U_VERSION", newRow, _version);

                    nextLineId++;
                }

                oTargetMatrix.LoadFromDataSource();
                oTargetMatrix.AutoResizeColumns();

                ProcurementCosting.UpdateTrimsQuantityFromSubForm(oParentForm, _parentRow, _parentLineId, totalQuantity);

                if (oParentForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oParentForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                oParentForm.Freeze(false);
                frozen = false;

                UnregisterOpenForm();

                SAPbouiCOM.Form oSubForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                oSubForm.Close();

                Global.GFunc.ShowSuccess("Size/Color details saved successfully.");
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Size/Color Save Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oParentForm != null)
                    oParentForm.Freeze(false);
            }
        }

        private void BTNCNCEL_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                int result = Application.SBO_Application.MessageBox(
                    "Are you sure you want to close this form?\n\nAny unsaved changes will be discarded.",
                    1,
                    "Yes",
                    "No");

                if (result != 1)
                    return;

                UnregisterOpenForm();

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                oForm.Close();
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Cancel Size/Color Form Error: {ex.Message}");
            }
        }

        //________________________________________________________CFL______________________________________________________
        private void GRDSCLSZ_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (pVal.Row < 0)
                    return;

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                string cflUID = cflArg.ChooseFromListUID;

                if (cflUID != "CFL_CLR" && cflUID != "CFL_SIZE")
                    return;

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);
                SAPbouiCOM.Conditions oConditions = new SAPbouiCOM.Conditions();

                SAPbouiCOM.Condition oCondition = oConditions.Add();
                oCondition.Alias = "U_ACTIVE";
                oCondition.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                oCondition.CondVal = "Y";

                oCFL.SetConditions(oConditions);
            }
            catch (Exception ex)
            {
                BubbleEvent = false;
                Global.GFunc.ShowError($"Size Color CFL Filter Error: {ex.Message}");
            }
        }

        private void GRDSCLSZ_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool isFrozen = false;

            try
            {
                if (pVal.Row < 0)
                    return;

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                string cflUID = cflArg.ChooseFromListUID;

                if (cflUID != "CFL_CLR" && cflUID != "CFL_SIZE")
                    return;

                SAPbouiCOM.DataTable selectedObjects = cflArg.SelectedObjects;

                if (selectedObjects == null || selectedObjects.Rows.Count == 0)
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.Grid oGrid = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSCLSZ").Specific;
                SAPbouiCOM.DataTable oDataTable = oGrid.DataTable;

                int rowIndex = oGrid.GetDataTableRowIndex(pVal.Row);

                if (rowIndex < 0 || rowIndex >= oDataTable.Rows.Count)
                    return;

                string code = Convert.ToString(selectedObjects.GetValue("Code", 0)).Trim();

                if (string.IsNullOrWhiteSpace(code))
                {
                    Global.GFunc.ShowError("Selected Code cannot be empty.");
                    return;
                }

                oForm.Freeze(true);
                isFrozen = true;

                switch (cflUID)
                {
                    case "CFL_CLR":
                        string colorName = Convert.ToString(selectedObjects.GetValue("Name", 0)).Trim();
                        oDataTable.SetValue("RM Color Code", rowIndex, code);
                        oDataTable.SetValue("RM Color Name", rowIndex, colorName);
                        break;

                    case "CFL_SIZE":
                        oDataTable.SetValue("Material Size", rowIndex, code);
                        break;
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Size Color CFL Selection Error: {ex.Message}");
            }
            finally
            {
                if (isFrozen && oForm != null)
                    oForm.Freeze(false);
            }
        }


        //________________________________________________________User Defined___________________________________________

        private int GetNextLineId(SAPbouiCOM.DBDataSource oDataSource)
        {
            int maxLineId = 0;

            for (int i = 0; i < oDataSource.Size; i++)
            {
                if (int.TryParse(oDataSource.GetValue("LineId", i).Trim(), out int lineId))
                    maxLineId = Math.Max(maxLineId, lineId);
            }

            return maxLineId + 1;
        }

        private void RemoveEmptyDetailRows(SAPbouiCOM.DBDataSource oDataSource)
        {
            for (int i = oDataSource.Size - 1; i >= 0; i--)
            {
                string lineId = oDataSource.GetValue("LineId", i).Trim();
                string itemCode = oDataSource.GetValue("U_ITEMCODE", i).Trim();
                string position = oDataSource.GetValue("U_POSITION", i).Trim();
                string baseLine = oDataSource.GetValue("U_BASELINE", i).Trim();

                if (string.IsNullOrWhiteSpace(lineId) &&
                    string.IsNullOrWhiteSpace(itemCode) &&
                    string.IsNullOrWhiteSpace(position) &&
                    string.IsNullOrWhiteSpace(baseLine))
                {
                    oDataSource.RemoveRecord(i);
                }
            }
        }

        private void ConfigureGridEditability()
        {
            try
            {
                bool showColor = _applicability == "C" || _applicability == "B";
                bool showSize = _applicability == "S" || _applicability == "B";

                // Color columns
                GRDSCLSZ.Columns.Item("Color Code").Visible = showColor;
                GRDSCLSZ.Columns.Item("Color Name").Visible = showColor;
                GRDSCLSZ.Columns.Item("RM Color Code").Visible = showColor;
                GRDSCLSZ.Columns.Item("RM Color Name").Visible = showColor;

                // Size columns
                GRDSCLSZ.Columns.Item("FG Size Code").Visible = showSize;
                GRDSCLSZ.Columns.Item("FG Size Name").Visible = showSize;
                GRDSCLSZ.Columns.Item("Material Size").Visible = showSize;

                // Editable columns
                GRDSCLSZ.Columns.Item("RM Color Code").Editable = showColor;
                GRDSCLSZ.Columns.Item("RM Color Name").Editable = false;
                GRDSCLSZ.Columns.Item("Material Size").Editable = showSize;
                GRDSCLSZ.Columns.Item("Quantity").Editable = true;

                // Read-only columns
                GRDSCLSZ.Columns.Item("#").Editable = false;
                GRDSCLSZ.Columns.Item("Color Code").Editable = false;
                GRDSCLSZ.Columns.Item("Color Name").Editable = false;
                GRDSCLSZ.Columns.Item("FG Size Code").Editable = false;
                GRDSCLSZ.Columns.Item("FG Size Name").Editable = false;
                GRDSCLSZ.Columns.Item("BaseLine").Editable = false;
                GRDSCLSZ.Columns.Item("Version").Editable = false;

                // Resize visible columns
                GRDSCLSZ.AutoResizeColumns();
                GRDSCLSZ.Columns.Item("#").Width = 35;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Configure Grid Visibility Error: {ex.Message}");
                throw;
            }
        }

        public void InitializeContext(string parentFormUID, int parentRow, string parentLineId, string itemCode, string position, string applicability, int draftDocEntry, string version)
        {
            SAPbouiCOM.Form oForm = null;
            bool isFrozen = false;

            try
            {
                if (string.IsNullOrWhiteSpace(itemCode))
                    throw new ArgumentException("Item Code cannot be empty.");

                if (draftDocEntry <= 0)
                    throw new ArgumentException("Invalid Draft Order Entry.");

                if (applicability != "S" && applicability != "C" && applicability != "B")
                    throw new ArgumentException("Invalid Size and Color Applicability.");

                _parentFormUID = parentFormUID;
                _parentRow = parentRow;
                _parentLineId = parentLineId;
                _itemCode = itemCode;
                _position = position;
                _applicability = applicability;
                _draftDocEntry = draftDocEntry;
                _version = version;

                oForm = Application.SBO_Application.Forms.Item(this.UIAPIRawForm.UniqueID);
                oForm.Freeze(true);
                isFrozen = true;

                ETITMCOD.Value = _itemCode;
                ETPSTION.Value = _position;

                LoadExistingOrDraftData();
                ConfigureGridEditability();
                RegisterOpenForm(_parentFormUID, this.UIAPIRawForm.UniqueID);
            }
            catch (Exception ex)
            {
                throw new Exception($"Size Color Context Initialization Error: {ex.Message}", ex);
            }
            finally
            {
                if (isFrozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        public static bool TryActivateExisting(string parentFormUID)
        {
            if (!_openSubForms.ContainsKey(parentFormUID))
                return false;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(_openSubForms[parentFormUID]);
                oForm.Visible = true;
                oForm.Select();
                return true;
            }
            catch
            {
                _openSubForms.Remove(parentFormUID);
                return false;
            }
        }

        private void RegisterOpenForm(string parentFormUID, string formUID)
        {
            _openSubForms[parentFormUID] = formUID;
        }

        private void UnregisterOpenForm()
        {
            if (_openSubForms.ContainsKey(_parentFormUID))
                _openSubForms.Remove(_parentFormUID);
        }

        private void LoadExistingOrDraftData()
        {
            SAPbouiCOM.Form oParentForm = Application.SBO_Application.Forms.Item(_parentFormUID);
            SAPbouiCOM.Matrix oParentMatrix = (SAPbouiCOM.Matrix)oParentForm.Items.Item("MTXTMTRM").Specific;
            SAPbouiCOM.DBDataSource oDBDataSource = oParentForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTASC");

            oParentMatrix.FlushToDataSource();

            List<int> existingRows = new List<int>();
            bool hasColor = false;
            bool hasSize = false;

            for (int i = 0; i < oDBDataSource.Size; i++)
            {
                string baseLine = oDBDataSource.GetValue("U_BASELINE", i).Trim();
                string version = oDBDataSource.GetValue("U_VERSION", i).Trim();
                string itemCode = oDBDataSource.GetValue("U_ITEMCODE", i).Trim();
                string position = oDBDataSource.GetValue("U_POSITION", i).Trim();

                if (baseLine != _parentLineId || !IsSameVersion(version))
                    continue;

                if (itemCode != _itemCode || position != _position)
                    continue;

                existingRows.Add(i);

                if (!string.IsNullOrWhiteSpace(oDBDataSource.GetValue("U_CLCODE", i)))
                    hasColor = true;

                if (!string.IsNullOrWhiteSpace(oDBDataSource.GetValue("U_SIZECODE", i)))
                    hasSize = true;
            }

            string existingApplicability = hasColor && hasSize ? "B" : hasColor ? "C" : hasSize ? "S" : "";

            if (existingRows.Count > 0 && existingApplicability == _applicability)
            {
                LoadExistingRows(oDBDataSource, existingRows);
                return;
            }

            LoadDraftSizeColorData();
        }

        private bool IsSameVersion(string version)
        {
            return string.Equals(version.Trim(), _version.Trim(), StringComparison.OrdinalIgnoreCase)
                || (int.TryParse(version, out int oldVersion) &&
                    int.TryParse(_version, out int currentVersion) &&
                    oldVersion == currentVersion);
        }

        private void LoadExistingRows(SAPbouiCOM.DBDataSource oDBDataSource, List<int> existingRows)
        {
            SAPbouiCOM.DataTable oDataTable = GRDSCLSZ.DataTable;
            oDataTable.Rows.Clear();

            for (int i = 0; i < existingRows.Count; i++)
            {
                int sourceRow = existingRows[i];

                oDataTable.Rows.Add(1);

                oDataTable.SetValue("#", i, i + 1);
                oDataTable.SetValue("Color Code", i, oDBDataSource.GetValue("U_CLCODE", sourceRow).Trim());
                oDataTable.SetValue("Color Name", i, oDBDataSource.GetValue("U_CLNAME", sourceRow).Trim());
                oDataTable.SetValue("FG Size Code", i, oDBDataSource.GetValue("U_SIZECODE", sourceRow).Trim());
                oDataTable.SetValue("FG Size Name", i, oDBDataSource.GetValue("U_SIZENAME", sourceRow).Trim());
                oDataTable.SetValue("RM Color Code", i, oDBDataSource.GetValue("U_RMCLCODE", sourceRow).Trim());
                oDataTable.SetValue("RM Color Name", i, oDBDataSource.GetValue("U_RMCLNAME", sourceRow).Trim());
                oDataTable.SetValue("Material Size", i, oDBDataSource.GetValue("U_MATLSIZE", sourceRow).Trim());
                oDataTable.SetValue("Quantity", i, oDBDataSource.GetValue("U_QUANTITY", sourceRow).Trim());
                oDataTable.SetValue("BaseLine", i, int.Parse(_parentLineId));
                oDataTable.SetValue("Version", i, int.Parse(_version));
            }

            GRDSCLSZ.AutoResizeColumns();
        }

        private void LoadDraftSizeColorData()
        {
            SAPbobsCOM.Recordset oRS = null;
            SAPbouiCOM.Form oForm = null;
            bool isFrozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(this.UIAPIRawForm.UniqueID);
                SAPbouiCOM.DataTable oDataTable = oForm.DataSources.DataTables.Item("DTSBCRSZ");

                string query = BuildDraftSizeColorQuery();

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);

                oForm.Freeze(true);
                isFrozen = true;

                oDataTable.Rows.Clear();
                int rowIndex = 0;

                while (!oRS.EoF)
                {
                    oDataTable.Rows.Add(1);
                    oDataTable.SetValue("#", rowIndex, rowIndex + 1);
                    oDataTable.SetValue("Color Code", rowIndex, Convert.ToString(oRS.Fields.Item("ColorCode").Value));
                    oDataTable.SetValue("Color Name", rowIndex, Convert.ToString(oRS.Fields.Item("ColorName").Value));
                    oDataTable.SetValue("FG Size Code", rowIndex, Convert.ToString(oRS.Fields.Item("SizeCode").Value));
                    oDataTable.SetValue("FG Size Name", rowIndex, Convert.ToString(oRS.Fields.Item("SizeName").Value));
                    //oDataTable.SetValue("BaseLine", rowIndex, _parentRow);
                    oDataTable.SetValue("BaseLine", rowIndex, int.Parse(_parentLineId));
                    oDataTable.SetValue("Version", rowIndex, int.Parse(_version));
                    oDataTable.SetValue("Quantity", rowIndex, 0);

                    rowIndex++;
                    oRS.MoveNext();
                }

                GRDSCLSZ.AutoResizeColumns();

                if (rowIndex == 0)
                    Global.GFunc.ShowWarning("No Size or Color data found for the selected Draft Order.");
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Load Draft Size Color Error: {ex.Message}");
                throw;
            }
            finally
            {
                if (isFrozen && oForm != null)
                    oForm.Freeze(false);

                if (oRS != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
            }
        }

        private List<decimal> ValidateGridQuantities()
        {
            SAPbouiCOM.DataTable oDataTable = GRDSCLSZ.DataTable;
            List<decimal> quantities = new List<decimal>();

            if (oDataTable.Rows.Count == 0)
                throw new Exception("No Size/Color rows available to save.");

            for (int i = 0; i < oDataTable.Rows.Count; i++)
            {
                string quantityText = Convert.ToString(
                    oDataTable.GetValue("Quantity", i),
                    CultureInfo.InvariantCulture).Trim();

                if (string.IsNullOrWhiteSpace(quantityText))
                    throw new Exception($"Quantity is required in row {i + 1}.");

                if (!decimal.TryParse(quantityText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal quantity) &&
                    !decimal.TryParse(quantityText, NumberStyles.Number, CultureInfo.InvariantCulture, out quantity))
                    throw new Exception($"Invalid Quantity in row {i + 1}.");

                if (quantity < 0)
                    throw new Exception($"Negative Quantity is not allowed in row {i + 1}.");

                quantities.Add(quantity);
            }

            return quantities;
        }

        private string BuildDraftSizeColorQuery()
        {
            if (_draftDocEntry <= 0)
                throw new InvalidOperationException("Invalid Draft Order Entry.");

            string query;

            switch (_applicability)
            {
                case "S":
                    query = $@"
                                SELECT DISTINCT
                                    '' AS ""ColorCode"",
                                    '' AS ""ColorName"",
                                    T1.""U_FGSIZE"" AS ""SizeCode"",
                                    IFNULL(T2.""Name"", '') AS ""SizeName""
                                FROM ""OQUT"" T0
                                INNER JOIN ""QUT1"" T1 ON T0.""DocEntry"" = T1.""DocEntry""
                                LEFT JOIN ""@FIL_MH_SIZEMSTR"" T2 ON T1.""U_FGSIZE"" = T2.""Code""
                                WHERE T0.""DocEntry"" = {_draftDocEntry}
                                    AND IFNULL(TRIM(T1.""U_FGSIZE""), '') <> ''
                                ORDER BY ""SizeCode""";
                                    break;

                case "C":
                        query = $@"
                                SELECT DISTINCT
                                    T1.""U_FGCOLOUR"" AS ""ColorCode"",
                                    T1.""U_FGCOLRNM"" AS ""ColorName"",
                                    '' AS ""SizeCode"",
                                    '' AS ""SizeName""
                                FROM ""OQUT"" T0
                                INNER JOIN ""QUT1"" T1 ON T0.""DocEntry"" = T1.""DocEntry""
                                WHERE T0.""DocEntry"" = {_draftDocEntry}
                                    AND IFNULL(TRIM(T1.""U_FGCOLOUR""), '') <> ''
                                ORDER BY ""ColorCode""";
                        break;

                case "B":
                    query = $@"
                                SELECT DISTINCT
                                    T1.""U_FGCOLOUR"" AS ""ColorCode"",
                                    T1.""U_FGCOLRNM"" AS ""ColorName"",
                                    T1.""U_FGSIZE"" AS ""SizeCode"",
                                    IFNULL(T2.""Name"", '') AS ""SizeName""
                                FROM ""OQUT"" T0
                                INNER JOIN ""QUT1"" T1 ON T0.""DocEntry"" = T1.""DocEntry""
                                LEFT JOIN ""@FIL_MH_SIZEMSTR"" T2 ON T1.""U_FGSIZE"" = T2.""Code""
                                WHERE T0.""DocEntry"" = {_draftDocEntry}
                                    AND IFNULL(TRIM(T1.""U_FGCOLOUR""), '') <> ''
                                    AND IFNULL(TRIM(T1.""U_FGSIZE""), '') <> ''
                                ORDER BY ""ColorCode"", ""SizeCode""";
                    break;

                default:
                    throw new InvalidOperationException("Invalid Size and Color Applicability.");
            }

            return query;
        }


    }
}
