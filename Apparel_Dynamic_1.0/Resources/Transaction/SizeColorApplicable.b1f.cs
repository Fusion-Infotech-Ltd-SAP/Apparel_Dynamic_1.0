using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Apparel_Dynamic_1._0.Helper;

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

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.BTNSAVE = ((SAPbouiCOM.Button)(this.GetItem("BTNSAVE").Specific));
            this.BTNCNCEL = ((SAPbouiCOM.Button)(this.GetItem("BTNCNCEL").Specific));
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

        public void InitializeContext(string parentFormUID, int parentRow, string itemCode, string position, string applicability, int draftDocEntry, string version)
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

                LoadDraftSizeColorData();
                ConfigureGridEditability();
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
                    oDataTable.SetValue("BaseLine", rowIndex, _parentRow);
                    oDataTable.SetValue("Version", rowIndex, int.Parse(_version));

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

        private SAPbouiCOM.StaticText StaticText0;
        private SAPbouiCOM.EditText EditText0;
    }
}
