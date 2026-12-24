using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Apparel_Dynamic_1._0.Helper;
using System.Globalization;


namespace Apparel_Dynamic_1._0.Resources.Transaction
{
    [FormAttribute("Apparel_Dynamic_1._0.Resources.Transaction.ProcurementCosting", "Resources/Transaction/ProcurementCosting.b1f")]
    class ProcurementCosting : UserFormBase
    {
        public ProcurementCosting()
        {
        }



        private SAPbouiCOM.StaticText STSTYLCD, STYLDESC, STAVGDTL, STCUSTCD, STCUSTNM, STDRFTNO, STCADNO, STDOCNUM, STDOCDAT, STVERSON, STODRQTY, STOLRNCE, STTLQTY, STFOB, STREMRKS, STCOLOR, STCONTNT, STLPRCST, STTLCSEL;    

        private SAPbouiCOM.EditText ETSTYLCD, ETYLDESC, ETSLNTRY, ETCUSTCD, ETCUSTNM, ETDRFTNO, ETDFNTRY, ETCADNO, ETCDNTRY, ETDOCNUM, ETDOCDAT, ETVERSON, ETODRQTY, ETOLRNCE, ETTLQTY, ETDOCTRY, ETREMRKS, ETLPRCST, ETTLCSEL;

        private SAPbouiCOM.ComboBox CBSERIES;

        private SAPbouiCOM.LinkedButton LKSTYLCD, LKCUSTCD, LKCADNO, LKDRFTNO;

        private SAPbouiCOM.Folder TABFAB, TABTRMS, TABOTCST, TABPRCST, TABCSTEL, TABCOMM, TABSUMM, TABVRSN, TABTMFAB, TABTPTRM, TABATTCH;

        private SAPbouiCOM.Matrix MTXFOB, MTXATTCH, MTXCOLOR, MTXTMFAB, MTXTRMS, MTXOTCST, MTXPRCST, MTXCSTEL, MTXSUMRY, MTXCOMSN, MTXTMTRM;

        

        private SAPbouiCOM.Grid GRDFAB, GRDVRSN, GRDAVGDT;

       

        private SAPbouiCOM.Button ADDButton, BTNCANCEL, BTNLDFAB, BTNLDCEL, BTNSAVE, BTVRSN, BRWSBTN, DISPBTN, DELBTN, BTNADFOB;

        private bool _isUpdatingTrims = false;
        private const string ManualPriceList = "-1";
        private string _previousSizeColorApplicability = "";
        private int _previousSizeColorRow = -1;


        public override void OnInitializeComponent()
        {
            //                   StaticText
            this.STSTYLCD = ((SAPbouiCOM.StaticText)(this.GetItem("STSTYLCD").Specific));
            this.STYLDESC = ((SAPbouiCOM.StaticText)(this.GetItem("STYLDESC").Specific));
            this.STCUSTCD = ((SAPbouiCOM.StaticText)(this.GetItem("STCUSTCD").Specific));
            this.STCUSTNM = ((SAPbouiCOM.StaticText)(this.GetItem("STCUSTNM").Specific));
            this.STDRFTNO = ((SAPbouiCOM.StaticText)(this.GetItem("STDRFTNO").Specific));
            this.STCADNO = ((SAPbouiCOM.StaticText)(this.GetItem("STCADNO").Specific));
            this.STDOCNUM = ((SAPbouiCOM.StaticText)(this.GetItem("STDOCNUM").Specific));
            this.STDOCDAT = ((SAPbouiCOM.StaticText)(this.GetItem("STDOCDAT").Specific));
            this.STVERSON = ((SAPbouiCOM.StaticText)(this.GetItem("STVERSON").Specific));
            this.STODRQTY = ((SAPbouiCOM.StaticText)(this.GetItem("STODRQTY").Specific));
            this.STOLRNCE = ((SAPbouiCOM.StaticText)(this.GetItem("STOLRNCE").Specific));
            this.STTLQTY = ((SAPbouiCOM.StaticText)(this.GetItem("STTLQTY").Specific));
            this.STFOB = ((SAPbouiCOM.StaticText)(this.GetItem("STFOB").Specific));
            this.STREMRKS = ((SAPbouiCOM.StaticText)(this.GetItem("STREMRKS").Specific));
            this.STCOLOR = ((SAPbouiCOM.StaticText)(this.GetItem("STCOLOR").Specific));
            this.STCONTNT = ((SAPbouiCOM.StaticText)(this.GetItem("STCONTNT").Specific));
            this.STLPRCST = ((SAPbouiCOM.StaticText)(this.GetItem("STLPRCST").Specific));
            this.STTLCSEL = ((SAPbouiCOM.StaticText)(this.GetItem("STTLCSEL").Specific));
            this.STAVGDTL = ((SAPbouiCOM.StaticText)(this.GetItem("STAVGDTL").Specific));
            //                   EditText
            this.ETSTYLCD = ((SAPbouiCOM.EditText)(this.GetItem("ETSTYLCD").Specific));
            this.ETSTYLCD.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETSTYLCD_ChooseFromListAfter);
            this.ETYLDESC = ((SAPbouiCOM.EditText)(this.GetItem("ETYLDESC").Specific));
            this.ETSLNTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETSLNTRY").Specific));
            this.ETCUSTCD = ((SAPbouiCOM.EditText)(this.GetItem("ETCUSTCD").Specific));
            this.ETCUSTCD.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETCUSTCD_ChooseFromListAfter);
            this.ETCUSTCD.ChooseFromListBefore += new SAPbouiCOM._IEditTextEvents_ChooseFromListBeforeEventHandler(this.ETCUSTCD_ChooseFromListBefore);
            this.ETCUSTNM = ((SAPbouiCOM.EditText)(this.GetItem("ETCUSTNM").Specific));
            this.ETDRFTNO = ((SAPbouiCOM.EditText)(this.GetItem("ETDRFTNO").Specific));
            this.ETDRFTNO.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETDRFTNO_ChooseFromListAfter);
            this.ETDRFTNO.ChooseFromListBefore += new SAPbouiCOM._IEditTextEvents_ChooseFromListBeforeEventHandler(this.ETDRFTNO_ChooseFromListBefore);
            this.ETDFNTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETDFNTRY").Specific));
            this.ETCADNO = ((SAPbouiCOM.EditText)(this.GetItem("ETCADNO").Specific));
            this.ETCDNTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETCDNTRY").Specific));
            this.ETDOCNUM = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCNUM").Specific));
            this.ETDOCDAT = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCDAT").Specific));
            this.ETVERSON = ((SAPbouiCOM.EditText)(this.GetItem("ETVERSON").Specific));
            this.ETODRQTY = ((SAPbouiCOM.EditText)(this.GetItem("ETODRQTY").Specific));
            this.ETOLRNCE = ((SAPbouiCOM.EditText)(this.GetItem("ETOLRNCE").Specific));
            this.ETOLRNCE.ValidateBefore += new SAPbouiCOM._IEditTextEvents_ValidateBeforeEventHandler(this.ETOLRNCE_ValidateBefore);
            this.ETOLRNCE.ValidateAfter += new SAPbouiCOM._IEditTextEvents_ValidateAfterEventHandler(this.ETOLRNCE_ValidateAfter);
            this.ETTLQTY = ((SAPbouiCOM.EditText)(this.GetItem("ETTLQTY").Specific));
            this.ETDOCTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCTRY").Specific));
            this.ETREMRKS = ((SAPbouiCOM.EditText)(this.GetItem("ETREMRKS").Specific));
            this.ETLPRCST = ((SAPbouiCOM.EditText)(this.GetItem("ETLPRCST").Specific));
            this.ETTLCSEL = ((SAPbouiCOM.EditText)(this.GetItem("ETTLCSEL").Specific));
            this.CBSERIES = ((SAPbouiCOM.ComboBox)(this.GetItem("CBSERIES").Specific));
            //                    LinkedButton
            this.LKSTYLCD = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKSTYLCD").Specific));
            this.LKCUSTCD = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKCUSTCD").Specific));
            this.LKCADNO = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKCADNO").Specific));
            this.LKDRFTNO = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKDRFTNO").Specific));
            //                   Folder
            this.TABFAB = ((SAPbouiCOM.Folder)(this.GetItem("TABFAB").Specific));
            this.TABTRMS = ((SAPbouiCOM.Folder)(this.GetItem("TABTRMS").Specific));
            this.TABOTCST = ((SAPbouiCOM.Folder)(this.GetItem("TABOTCST").Specific));
            this.TABPRCST = ((SAPbouiCOM.Folder)(this.GetItem("TABPRCST").Specific));
            this.TABCSTEL = ((SAPbouiCOM.Folder)(this.GetItem("TABCSTEL").Specific));
            this.TABCOMM = ((SAPbouiCOM.Folder)(this.GetItem("TABCOMM").Specific));
            this.TABSUMM = ((SAPbouiCOM.Folder)(this.GetItem("TABSUMM").Specific));
            this.TABVRSN = ((SAPbouiCOM.Folder)(this.GetItem("TABVRSN").Specific));
            this.TABTMFAB = ((SAPbouiCOM.Folder)(this.GetItem("TABTMFAB").Specific));
            this.TABTPTRM = ((SAPbouiCOM.Folder)(this.GetItem("TABTPTRM").Specific));
            //                   Matrix
            this.MTXFOB = ((SAPbouiCOM.Matrix)(this.GetItem("MTXFOB").Specific));
            this.MTXFOB.ValidateAfter += new SAPbouiCOM._IMatrixEvents_ValidateAfterEventHandler(this.MTXFOB_ValidateAfter);
            this.MTXFOB.ValidateBefore += new SAPbouiCOM._IMatrixEvents_ValidateBeforeEventHandler(this.MTXFOB_ValidateBefore);
            this.MTXCOLOR = ((SAPbouiCOM.Matrix)(this.GetItem("MTXCOLOR").Specific));
            this.MTXTMFAB = ((SAPbouiCOM.Matrix)(this.GetItem("MTXTMFAB").Specific));
            this.MTXTRMS = ((SAPbouiCOM.Matrix)(this.GetItem("MTXTRMS").Specific));
            this.MTXTRMS.ComboSelectBefore += new SAPbouiCOM._IMatrixEvents_ComboSelectBeforeEventHandler(this.MTXTRMS_ComboSelectBefore);
            this.MTXTRMS.DoubleClickAfter += new SAPbouiCOM._IMatrixEvents_DoubleClickAfterEventHandler(this.MTXTRMS_DoubleClickAfter);
            this.MTXTRMS.ChooseFromListAfter += new SAPbouiCOM._IMatrixEvents_ChooseFromListAfterEventHandler(this.MTXTRMS_ChooseFromListAfter);
            this.MTXTRMS.ChooseFromListBefore += new SAPbouiCOM._IMatrixEvents_ChooseFromListBeforeEventHandler(this.MTXTRMS_ChooseFromListBefore);
            this.MTXTRMS.ComboSelectAfter += new SAPbouiCOM._IMatrixEvents_ComboSelectAfterEventHandler(this.MTXTRMS_ComboSelectAfter);
            this.MTXTRMS.ValidateBefore += new SAPbouiCOM._IMatrixEvents_ValidateBeforeEventHandler(this.MTXTRMS_ValidateBefore);
            this.MTXTRMS.ValidateAfter += new SAPbouiCOM._IMatrixEvents_ValidateAfterEventHandler(this.MTXTRMS_ValidateAfter);
            this.MTXOTCST = ((SAPbouiCOM.Matrix)(this.GetItem("MTXOTCST").Specific));
            this.MTXPRCST = ((SAPbouiCOM.Matrix)(this.GetItem("MTXPRCST").Specific));
            this.MTXPRCST.ValidateAfter += new SAPbouiCOM._IMatrixEvents_ValidateAfterEventHandler(this.MTXPRCST_ValidateAfter);
            this.MTXCSTEL = ((SAPbouiCOM.Matrix)(this.GetItem("MTXCSTEL").Specific));
            this.MTXCSTEL.ValidateAfter += new SAPbouiCOM._IMatrixEvents_ValidateAfterEventHandler(this.MTXCSTEL_ValidateAfter);
            this.MTXSUMRY = ((SAPbouiCOM.Matrix)(this.GetItem("MTXSUMRY").Specific));
            this.MTXCOMSN = ((SAPbouiCOM.Matrix)(this.GetItem("MTXCOMSN").Specific));
            this.MTXCOMSN.ChooseFromListAfter += new SAPbouiCOM._IMatrixEvents_ChooseFromListAfterEventHandler(this.MTXCOMSN_ChooseFromListAfter);
            this.MTXCOMSN.ChooseFromListBefore += new SAPbouiCOM._IMatrixEvents_ChooseFromListBeforeEventHandler(this.MTXCOMSN_ChooseFromListBefore);
            this.MTXTMTRM = ((SAPbouiCOM.Matrix)(this.GetItem("MTXTMTRM").Specific));
            //                   Grid
            this.GRDFAB = ((SAPbouiCOM.Grid)(this.GetItem("GRDFAB").Specific));
            this.GRDVRSN = ((SAPbouiCOM.Grid)(this.GetItem("GRDVRSN").Specific));
            this.GRDAVGDT = ((SAPbouiCOM.Grid)(this.GetItem("GRDAVGDT").Specific));
            //                   Button
            this.ADDButton = ((SAPbouiCOM.Button)(this.GetItem("1").Specific));
            this.BTNCANCEL = ((SAPbouiCOM.Button)(this.GetItem("2").Specific));
            this.BTNLDFAB = ((SAPbouiCOM.Button)(this.GetItem("BTNLDFAB").Specific));
            this.BTNLDCEL = ((SAPbouiCOM.Button)(this.GetItem("BTNLDCEL").Specific));
            this.BTNLDCEL.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNLDCEL_PressedAfter);
            this.BTNSAVE = ((SAPbouiCOM.Button)(this.GetItem("BTNSAVE").Specific));
            this.BTVRSN = ((SAPbouiCOM.Button)(this.GetItem("BTVRSN").Specific));
            this.TABATTCH = ((SAPbouiCOM.Folder)(this.GetItem("TABATTCH").Specific));
            this.MTXATTCH = ((SAPbouiCOM.Matrix)(this.GetItem("MTXATTCH").Specific));
            this.BRWSBTN = ((SAPbouiCOM.Button)(this.GetItem("BRWSBTN").Specific));
            this.BRWSBTN.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BRWSBTN_PressedAfter);
            this.DISPBTN = ((SAPbouiCOM.Button)(this.GetItem("DISPBTN").Specific));
            this.DISPBTN.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.DISPBTN_PressedAfter);
            this.DELBTN = ((SAPbouiCOM.Button)(this.GetItem("DELBTN").Specific));
            this.DELBTN.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.DELBTN_PressedAfter);
            this.BTNADFOB = ((SAPbouiCOM.Button)(this.GetItem("BTNADFOB").Specific));
            this.OnCustomInitialize();

        }

        public override void OnInitializeFormEvents()
        {
            this.ResizeAfter += new SAPbouiCOM.Framework.FormBase.ResizeAfterHandler(this.Form_ResizeAfter);
            this.DataLoadAfter += new DataLoadAfterHandler(this.Form_DataLoadAfter);

        }



        private void OnCustomInitialize()
        {

        }

        private void Form_DataLoadAfter(ref SAPbouiCOM.BusinessObjectInfo pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                oForm.Freeze(true);
                frozen = true;

                RefreshOtherCostMatrixEditability(oForm);
                RefreshTrimsMatrixEditability(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Procurement Costing DataLoadAfter Error: {ex.Message}");
            }
            finally
            {
                if (frozen)
                    oForm.Freeze(false);
            }
        }

        //________________________________________________________DOuble CLick_________________________________
        //private void MTXTRMS_DoubleClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        //{
        //    try
        //    {
        //        if (pVal.Row <= 0)
        //            return;

        //        SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

        //        if (!CanModifyTrims(oForm))
        //            return;

        //        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
        //        int row = pVal.Row;

        //        if (row > oMatrix.RowCount)
        //            return;

        //        string itemCode = GetTrimsCellValue(oMatrix, "CLITMCOD", row);
        //        string position = GetTrimsCellValue(oMatrix, "CLPOSTN", row);
        //        string applicability = GetTrimsComboValue(oMatrix, "CLSZCLAP", row);

        //        if (string.IsNullOrWhiteSpace(itemCode))
        //        {
        //            Global.GFunc.ShowWarning("Please select an Item Code first.");
        //            return;
        //        }

        //        if (applicability == "N")
        //        {
        //            Application.SBO_Application.StatusBar.SetText("Size and Color are not applicable. Please enter the quantity manually.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
        //            return;
        //        }

        //        if (applicability != "S" && applicability != "C" && applicability != "B")
        //        {
        //            Global.GFunc.ShowWarning("Please select a valid Size and Color Applicability.");
        //            return;
        //        }

        //        string draftEntry = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDFNTRY").Specific).Value.Trim();
        //        string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

        //        if (!int.TryParse(draftEntry, out int draftDocEntry) || draftDocEntry <= 0)
        //        {
        //            Global.GFunc.ShowWarning("Please select a Draft Order first.");
        //            return;
        //        }

        //        string currentStep = "Creating Size Color Applicable Form";

        //        try
        //        {
        //            SizeColorApplicable oSizeColorForm = new SizeColorApplicable();

        //            currentStep = "Showing Size Color Applicable Form";
        //            oSizeColorForm.Show();

        //            currentStep = "Initializing Size Color Applicable Context";
        //            oSizeColorForm.InitializeContext(oForm.UniqueID, row, itemCode, position, applicability, draftDocEntry, version);
        //        }
        //        catch (Exception ex)
        //        {
        //            Global.GFunc.ShowError($"Size Color Applicable Error [{currentStep}]: {ex.Message}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Global.GFunc.ShowError($"Trims Double Click Error: {ex.Message}");
        //    }
        //}

        private void MTXTRMS_DoubleClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (pVal.Row <= 0)
                    return;

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
                int row = pVal.Row;

                if (row > oMatrix.RowCount)
                    return;

                string itemCode = GetTrimsCellValue(oMatrix, "CLITMCOD", row);
                string position = GetTrimsCellValue(oMatrix, "CLPOSTN", row);
                string applicability = GetTrimsComboValue(oMatrix, "CLSZCLAP", row);

                if (string.IsNullOrWhiteSpace(itemCode))
                {
                    Global.GFunc.ShowError($"Please select an Item Code in row {row} before opening Size/Color Applicability.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(position))
                {
                    Global.GFunc.ShowError($"Please select a Position for Item '{itemCode}' in row {row}.");
                    return;
                }

                if (applicability == "N")
                {
                    Application.SBO_Application.StatusBar.SetText(
                        "Size and Color are not applicable. Please enter the quantity manually.",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                    return;
                }

                if (applicability != "S" && applicability != "C" && applicability != "B")
                {
                    Global.GFunc.ShowError("Please select a valid Size and Color Applicability.");
                    return;
                }

                string parentLineId = GetParentTrimsLineId(oForm, row);

                if (string.IsNullOrWhiteSpace(parentLineId))
                {
                    Global.GFunc.ShowError("Unable to identify the selected Trims Line ID.");
                    return;
                }

                string draftEntry = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDFNTRY").Specific).Value.Trim();
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

                if (!int.TryParse(draftEntry, out int draftDocEntry) || draftDocEntry <= 0)
                {
                    Global.GFunc.ShowError("Please select a Draft Order first.");
                    return;
                }

                if (SizeColorApplicable.TryActivateExisting(oForm.UniqueID))
                {
                    Global.GFunc.ShowWarning("Size/Color Applicability form is already open. The existing form has been brought into focus.");
                    return;
                }

                string currentStep = "Creating Size Color Applicable Form";

                try
                {
                    SizeColorApplicable oSizeColorForm = new SizeColorApplicable();

                    currentStep = "Showing Size Color Applicable Form";
                    oSizeColorForm.Show();

                    currentStep = "Initializing Size Color Applicable Context";

                    oSizeColorForm.InitializeContext(
                        oForm.UniqueID,
                        row,
                        parentLineId,
                        itemCode,
                        position,
                        applicability,
                        draftDocEntry,
                        version);
                }
                catch (Exception ex)
                {
                    Global.GFunc.ShowError($"Size Color Applicable Error [{currentStep}]: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Trims Double Click Error: {ex.Message}");
            }
        }

        //_______________________________________________________Validate After_____________________________________________________
        private void MTXCSTEL_ValidateAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (pVal.ColUID != "CLAMT" || pVal.Row <= 0)
                return;

            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

            CalculateMatrixTotal(oForm, "MTXCSTEL", "CLAMT", "ETTLCSEL");
        }

        private void MTXPRCST_ValidateAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (pVal.ColUID != "CLCOST" || pVal.Row <= 0)
                return;

            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

            CalculateMatrixTotal(oForm, "MTXPRCST", "CLCOST", "ETLPRCST");
        }

        private void ETOLRNCE_ValidateBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                string value = ETOLRNCE.Value.Trim();

                if (string.IsNullOrWhiteSpace(value))
                    return;

                if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal tolerance) || tolerance < 0)
                {
                    Global.GFunc.ShowError("Please enter a valid non-negative tolerance percentage.");
                    BubbleEvent = false;
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Tolerance Validation Error: {ex.Message}");
                BubbleEvent = false;
            }
        }

        private void ETOLRNCE_ValidateAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (_isUpdatingTrims || !pVal.ActionSuccess || !pVal.ItemChanged)
                return;

            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                _isUpdatingTrims = true;

                oForm.Freeze(true);
                frozen = true;

                // Calculate Header Total Quantity
                CalculateHeaderTotalQuantity(oForm);

                // Recalculate All Trims Rows
                RecalculateAllTrimsRows(oForm);

                SetTrimsUpdateMode(oForm);

                oForm.Freeze(false);
                frozen = false;

                // Refresh Production Costing
                if (!string.IsNullOrWhiteSpace(ETSTYLCD.Value) && !string.IsNullOrWhiteSpace(ETDRFTNO.Value))
                {
                    decimal totalQty = decimal.Parse(ETTLQTY.Value, CultureInfo.CurrentCulture);

                    if (totalQty > 0)
                        LoadProcessCosting(oForm);
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Tolerance Quantity Calculation Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);

                _isUpdatingTrims = false;
            }
        }
        //________________________________________________________Lost Focus________________________________________________________
        private void ETOLRNCE_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (_isUpdatingTrims || !pVal.ItemChanged)
                return;

            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                _isUpdatingTrims = true;

                decimal orderQty = decimal.TryParse(ETODRQTY.Value, out decimal qty) ? qty : 0;
                decimal toleranceRate = decimal.TryParse(ETOLRNCE.Value, out decimal rate) ? rate : 0;

                decimal totalQty = orderQty + (orderQty * toleranceRate / 100);

                oForm.Freeze(true);
                frozen = true;

                ETTLQTY.Value = totalQty.ToString("0.######", CultureInfo.CurrentCulture);

                RecalculateAllTrimsRows(oForm);

                oForm.Freeze(false);
                frozen = false;

                LoadProcessCosting(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Tolerance Quantity Calculation Error: {ex.Message}");
            }
            finally
            {
                _isUpdatingTrims = false;

                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

       

        //__________________________________________________________Button__________________________________________________________

        private void BTNLDCEL_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE || oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE)
                {
                    Global.GFunc.ShowWarning("Cost Elements cannot be loaded in the current form mode.");
                    return;
                }

                LoadCostElements(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError("Load Cost Element Error: " + ex.Message);
            }
        }


        private void DELBTN_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                oForm.Freeze(true);

                SAPbouiCOM.DBDataSource DBDataSourceLine = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSATCH");
                SAPbouiCOM.Matrix MTXATTCH = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXATTCH").Specific;

                MTXATTCH.FlushToDataSource();

                for (int i = 1; i <= MTXATTCH.RowCount; i++)
                {
                    if (!MTXATTCH.IsRowSelected(i))
                        continue;

                    int rowIndex = i - 1;

                    if (rowIndex < 0 || rowIndex >= DBDataSourceLine.Size)
                    {
                        Application.SBO_Application.MessageBox("Invalid row index.");
                        return;
                    }

                    string filePath = ((SAPbouiCOM.EditText)MTXATTCH.Columns.Item("CLATTACH").Cells.Item(i).Specific).Value.Trim();

                    int result = Application.SBO_Application.MessageBox(
                        "Are you sure you want to delete this attachment?",
                        1,
                        "Yes",
                        "No"
                    );

                    if (result != 1)
                        return;

                    string rootPath = @"\\192.168.162.227\Attachment";
                    string username = @"192.168.162.227\Administrator";
                    string password = "Fu1@#sion";

                    if (!string.IsNullOrWhiteSpace(filePath))
                    {
                        NetworkShareHelper.DeleteFile(
                            filePath,
                            rootPath,
                            username,
                            password
                        );
                    }

                    DBDataSourceLine.RemoveRecord(rowIndex);

                    for (int j = 0; j < DBDataSourceLine.Size; j++)
                    {
                        DBDataSourceLine.Offset = j;
                        DBDataSourceLine.SetValue("LineId", j, (j + 1).ToString());
                    }

                    MTXATTCH.LoadFromDataSource();

                    if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                        oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                    Global.GFunc.ShowSuccess("Attachment deleted successfully.");

                    break;
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError("Attachment Delete Error: " + ex.Message);
            }
            finally
            {
                if (oForm != null)
                    oForm.Freeze(false);
            }

        }

        private void DISPBTN_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

            try
            {
                SAPbouiCOM.Matrix MTXATTCH = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXATTCH").Specific;

                for (int i = 1; i <= MTXATTCH.RowCount; i++)
                {
                    if (!MTXATTCH.IsRowSelected(i))
                        continue;

                    string filePath = ((SAPbouiCOM.EditText)MTXATTCH.Columns.Item("CLATTACH").Cells.Item(i).Specific).Value.Trim();

                    if (string.IsNullOrWhiteSpace(filePath))
                    {
                        Global.GFunc.ShowError("Attachment path is empty.");
                        return;
                    }

                    string rootPath = @"\\192.168.162.227\Attachment";
                    string username = @"192.168.162.227\Administrator";
                    string password = "Fu1@#sion";

                    NetworkShareHelper.OpenFile(filePath, rootPath, username, password);

                    return;
                }

                Global.GFunc.ShowWarning("Select an attachment row first.");
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError("Unable to open attachment: " + ex.Message);
            }

        }

        private void BRWSBTN_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            try
            {
                string docNum = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDOCNUM").Specific).Value.Trim();
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();
                if (string.IsNullOrWhiteSpace(docNum))
                {
                    Global.GFunc.ShowError("DocNum is not initialized yet");
                    return;
                }

                string sourceFile = FileDialogHelper.ShowFileDialog();

                if (string.IsNullOrWhiteSpace(sourceFile))
                    return;

                oForm.Freeze(true);

                SAPbouiCOM.DBDataSource DBDataSourceLine = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSATCH");
                SAPbouiCOM.Matrix MTXATTCH = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXATTCH").Specific;

                int lastRow = MTXATTCH.VisualRowCount;

                bool needNewRow = lastRow == 0 ||
                                  !string.IsNullOrWhiteSpace(((SAPbouiCOM.EditText)MTXATTCH.Columns.Item("CLATTACH").Cells.Item(lastRow).Specific).Value);

                if (needNewRow)
                {
                    Global.GFunc.SetNewLine(MTXATTCH, DBDataSourceLine, 1, "");
                    lastRow = MTXATTCH.VisualRowCount;
                }

                string rootPath = @"\\192.168.162.227\Attachment";
                string username = @"192.168.162.227\Administrator";
                string password = "Fu1@#sion";

                string formTitle = oForm.Title;
                string documentCode = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDOCNUM").Specific).Value.Trim();
                string serverFile = NetworkShareHelper.CopyFile(sourceFile, rootPath, username, password, formTitle, documentCode, lastRow);

                ((SAPbouiCOM.EditText)MTXATTCH.Columns.Item("CLATTACH").Cells.Item(lastRow).Specific).Value = serverFile;
                ((SAPbouiCOM.EditText)MTXATTCH.Columns.Item("CLVERSN").Cells.Item(lastRow).Specific).Value = version;

                MTXATTCH.FlushToDataSource();

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                Global.GFunc.ShowSuccess("Attachment copied successfully.");
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError("Attachment Error: " + ex.Message);
            }
            finally
            {
                if (oForm != null)
                    oForm.Freeze(false);
            }

        }

        //_____________________________________________________________________CFL__________________________________________________________

      

        private void MTXCOMSN_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (pVal.ColUID != "CLBPCODE" || pVal.Row <= 0)
                    return;

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

                if (cflArg.ChooseFromListUID != "CFLOCRD2")
                    return;

                SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

                if (dt == null || dt.Rows.Count == 0)
                    return;

                string cardCode = Convert.ToString(dt.GetValue("CardCode", 0)).Trim();
                string cardName = Convert.ToString(dt.GetValue("CardName", 0)).Trim();
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCOMSN").Specific;
                SAPbouiCOM.DBDataSource oDBDataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSCOMSN");

                oForm.Freeze(true);
                frozen = true;

                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLBPCODE").Cells.Item(pVal.Row).Specific).Value = cardCode;
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLBPNAME").Cells.Item(pVal.Row).Specific).Value = cardName;
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLVERSN").Cells.Item(pVal.Row).Specific).Value = version;

                oMatrix.FlushToDataSource();

                bool isLastRow = pVal.Row == oMatrix.VisualRowCount;

                if (isLastRow)
                {
                    int newRow = oDBDataSource.Size;

                    oDBDataSource.InsertRecord(newRow);
                    oDBDataSource.SetValue("LineId", newRow, (newRow + 1).ToString());
                    oDBDataSource.SetValue("U_CARDCODE", newRow, "");
                    oDBDataSource.SetValue("U_CARDNAME", newRow, "");
                    oDBDataSource.SetValue("U_PRCNTG", newRow, "");
                    oDBDataSource.SetValue("U_VERSION", newRow, "");

                    oMatrix.LoadFromDataSource();
                }

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Vendor CFL Selection Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }


        private void MTXCOMSN_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

                if (cflArg.ChooseFromListUID == "CFLOCRD2" && pVal.ColUID == "CLBPCODE")
                {
                    SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item("CFLOCRD2");
                    SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();

                    SAPbouiCOM.Condition oCon = oCons.Add();
                    oCon.Alias = "CardType";
                    oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon.CondVal = "S";

                    oCFL.SetConditions(oCons);
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Vendor CFL Filter Error: {ex.Message}");
                BubbleEvent = false;
            }
        }

        //private void ETDRFTNO_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        //{
        //    SAPbobsCOM.Recordset oRS = null;

        //    try
        //    {
        //        SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
        //        if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
        //            return;

        //        SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
        //        SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
        //        if (dt == null || dt.Rows.Count == 0)
        //            return;

        //        string docNum = dt.GetValue("DocNum", 0).ToString().Trim();
        //        string docEntry = dt.GetValue("DocEntry", 0).ToString().Trim();
        //        string styleCode = dt.GetValue("U_STYLECODE", 0).ToString().Trim();
        //        string totalQty = dt.GetValue("U_TOTALQTY", 0).ToString().Trim();


        //        SAPbouiCOM.EditText ETDRFTNO = (SAPbouiCOM.EditText)oForm.Items.Item("ETDRFTNO").Specific;
        //        ETDRFTNO.Value = docNum;

        //        SAPbouiCOM.EditText ETDFNTRY = (SAPbouiCOM.EditText)oForm.Items.Item("ETDFNTRY").Specific;
        //        ETDFNTRY.Value = docEntry;

        //        //SAPbouiCOM.EditText ETODRQTY = (SAPbouiCOM.EditText)oForm.Items.Item("ETODRQTY").Specific;
        //        //ETODRQTY.Value = totalQty;

        //        //SAPbouiCOM.EditText ETTLQTY = (SAPbouiCOM.EditText)oForm.Items.Item("ETTLQTY").Specific;
        //        //ETTLQTY.Value = totalQty;

        //        SAPbouiCOM.EditText ETODRQTY = (SAPbouiCOM.EditText)oForm.Items.Item("ETODRQTY").Specific;
        //        ETODRQTY.Value = totalQty;

        //        CalculateHeaderTotalQuantity(oForm);

        //        SAPbouiCOM.EditText ETCADNO = (SAPbouiCOM.EditText)oForm.Items.Item("ETCADNO").Specific;
        //        SAPbouiCOM.EditText ETCDNTRY = (SAPbouiCOM.EditText)oForm.Items.Item("ETCDNTRY").Specific;

        //        ETCADNO.Value = "";
        //        ETCDNTRY.Value = "";

        //        string safeStyleCode = styleCode.Replace("'", "''");


        //        string query = $@"SELECT TOP 1 ""DocNum"", ""DocEntry"" FROM ""@FIL_DH_CADFABCN"" WHERE ""U_STYLECODE"" = '{safeStyleCode}' AND ""U_SQNO"" = '{docNum}' ORDER BY ""DocEntry"" DESC";

        //        oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
        //        oRS.DoQuery(query);

        //        if (!oRS.EoF)
        //        {
        //            ETCADNO.Value = oRS.Fields.Item("DocNum").Value.ToString();
        //            ETCDNTRY.Value = oRS.Fields.Item("DocEntry").Value.ToString();
        //            LoadProcessCosting(oForm);
        //        }
        //        else
        //        {
        //            Global.GFunc.ShowWarning("No CAD Fabric Consumption record found for the selected Draft.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Global.GFunc.ShowError($"Draft ChooseFromListAfter Error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        if (oRS != null)
        //            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
        //    }
        //}

        private void ETDRFTNO_ChooseFromListAfter(object sboObject,SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbobsCOM.Recordset oRS = null;
            string currentStep = "Initialization";

            try
            {
                SAPbouiCOM.Form oForm =
                    Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                currentStep = "Reading CFL Selection";

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg =
                    (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

                SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

                if (dt == null || dt.Rows.Count == 0)
                    return;

                string docNum =
                    Convert.ToString(dt.GetValue("DocNum", 0)).Trim();

                string docEntry =
                    Convert.ToString(dt.GetValue("DocEntry", 0)).Trim();

                string styleCode =
                    Convert.ToString(dt.GetValue("U_STYLECODE", 0)).Trim();

                string totalQty =
                    Convert.ToString(dt.GetValue("U_TOTALQTY", 0)).Trim();

                // Step 1: Draft Number
                currentStep = "Setting ETDRFTNO";

                SAPbouiCOM.EditText ETDRFTNO =
                    (SAPbouiCOM.EditText)oForm.Items.Item("ETDRFTNO").Specific;

                ETDRFTNO.Value = docNum;

                // Step 2: Draft Entry
                currentStep = "Setting ETDFNTRY";

                SAPbouiCOM.EditText ETDFNTRY =
                    (SAPbouiCOM.EditText)oForm.Items.Item("ETDFNTRY").Specific;

                ETDFNTRY.Value = docEntry;

                // Step 3: Order Quantity
                currentStep = $"Setting ETODRQTY. Value: {totalQty}";

                SAPbouiCOM.EditText ETODRQTY =
                    (SAPbouiCOM.EditText)oForm.Items.Item("ETODRQTY").Specific;

                ETODRQTY.Value = totalQty;

                // Step 4: Total Quantity
                currentStep = "Calculating Header Total Quantity";

                CalculateHeaderTotalQuantity(oForm);

                // Step 5: Clear CAD
                currentStep = "Clearing CAD Fields";

                SAPbouiCOM.EditText ETCADNO =
                    (SAPbouiCOM.EditText)oForm.Items.Item("ETCADNO").Specific;

                SAPbouiCOM.EditText ETCDNTRY =
                    (SAPbouiCOM.EditText)oForm.Items.Item("ETCDNTRY").Specific;

                ETCADNO.Value = "";
                ETCDNTRY.Value = "";

                // Step 6: CAD Query
                currentStep = "Executing CAD Query";

                string safeStyleCode = styleCode.Replace("'", "''");
                string safeDocNum = docNum.Replace("'", "''");

                string query = $@"
            SELECT TOP 1
                ""DocNum"",
                ""DocEntry""
            FROM ""@FIL_DH_CADFABCN""
            WHERE ""U_STYLECODE"" = '{safeStyleCode}'
              AND ""U_SQNO"" = '{safeDocNum}'
            ORDER BY ""DocEntry"" DESC";

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(
                    SAPbobsCOM.BoObjectTypes.BoRecordset);

                oRS.DoQuery(query);

                if (!oRS.EoF)
                {
                    currentStep = "Setting ETCADNO";

                    ETCADNO.Value =
                        Convert.ToString(oRS.Fields.Item("DocNum").Value);

                    currentStep = "Setting ETCDNTRY";

                    ETCDNTRY.Value =
                        Convert.ToString(oRS.Fields.Item("DocEntry").Value);

                    currentStep = "Loading Process Costing";

                    LoadProcessCosting(oForm);
                }
                else
                {
                    Global.GFunc.ShowWarning(
                        "No CAD Fabric Consumption record found for the selected Draft.");
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"Draft CFL Error at [{currentStep}]: {ex.Message}");
            }
            finally
            {
                if (oRS != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
                }
            }
        }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            

        private void ETDRFTNO_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                string cflUID = cflArg.ChooseFromListUID;

                if (cflUID == "CFL_DRFT")
                {
                    SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                    string styleCode = ((SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLCD").Specific).Value.Trim();
                    string customerCode = ((SAPbouiCOM.EditText)oForm.Items.Item("ETCUSTCD").Specific).Value.Trim();

                    SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);
                    SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();

                    SAPbouiCOM.Condition oCon1 = oCons.Add();
                    oCon1.Alias = "U_STYLECODE";
                    oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon1.CondVal = styleCode;
                    oCon1.Relationship = SAPbouiCOM.BoConditionRelationship.cr_AND;

                    SAPbouiCOM.Condition oCon2 = oCons.Add();
                    oCon2.Alias = "CardCode";
                    oCon2.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon2.CondVal = customerCode;

                    oCFL.SetConditions(oCons);
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Error filtering Draft CFL: {ex.Message}");
                BubbleEvent = false;
            }
        }


        private void ETCUSTCD_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                return;

            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string cusCode = dt.GetValue("CardCode", 0).ToString();
            string cusDesc = dt.GetValue("CardName", 0).ToString();
            

            SAPbouiCOM.EditText ETCUSTCD = (SAPbouiCOM.EditText)oForm.Items.Item("ETCUSTCD").Specific;
            ETCUSTCD.Value = cusCode;

            SAPbouiCOM.EditText ETCUSTNM = (SAPbouiCOM.EditText)oForm.Items.Item("ETCUSTNM").Specific;
            ETCUSTNM.Value = cusDesc;

            LoadOtherCostParameters(oForm, cusCode);
        }

        private void ETCUSTCD_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            // Customer Code CFL Select Before 
            BubbleEvent = true;
            try
            {
                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                string cflUID = cflArg.ChooseFromListUID;

                if (cflUID == "CFL_OCRD")
                {
                    SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                    SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);
                    SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
                    SAPbouiCOM.Condition oCon1 = oCons.Add();
                    oCon1.Alias = "CardType";
                    oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon1.CondVal = "C";
                    oCFL.SetConditions(oCons);
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Error filtering Customer CFL:  {ex.Message}");
                BubbleEvent = false;
            }
        }

        private void ETSTYLCD_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                return;
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string styleCode = dt.GetValue("U_STYLECODE", 0).ToString();
            string styleDesc = dt.GetValue("U_STYLENM", 0).ToString();
            string stylEntry = dt.GetValue("DocEntry", 0).ToString();

            SAPbouiCOM.EditText ETSTYLCD = (SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLCD").Specific;
            ETSTYLCD.Value = styleCode;

            SAPbouiCOM.EditText ETYLDESC = (SAPbouiCOM.EditText)oForm.Items.Item("ETYLDESC").Specific;
            ETYLDESC.Value = styleDesc;

            SAPbouiCOM.EditText ETSLNTRY = (SAPbouiCOM.EditText)oForm.Items.Item("ETSLNTRY").Specific;
            ETSLNTRY.Value = stylEntry;

            //LoadProcessCosting(oForm);

        }


        private void MTXTRMS_ChooseFromListAfter(object sboObject,SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                if (pVal.Row <= 0)
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg =(SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

                SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

                if (dt == null || dt.Rows.Count == 0)
                    return;

                SAPbouiCOM.Matrix oMatrix =(SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

                int row = pVal.Row;

                if (row > oMatrix.RowCount)
                    return;

                oForm.Freeze(true);
                frozen = true;

                switch (pVal.ColUID)
                {
                    // Item Type
                    case "CLTYPE":

                        if (cflArg.ChooseFromListUID != "CFL_TYPE")
                            return;

                        string selectedItemType = Convert.ToString(dt.GetValue("U_ITEMTYPE", 0)).Trim();

                        if (string.IsNullOrWhiteSpace(selectedItemType))
                        {
                            Global.GFunc.ShowError("Selected Item Type is invalid.");
                            return;
                        }

                        oMatrix.SetCellWithoutValidation( row, "CLTYPE", selectedItemType);
                        break;
                    // Item Code and Item Description
                    // Item Code and Item Description
                    case "CLITMCOD":

                        if (cflArg.ChooseFromListUID != "CFL_ITM")
                            return;

                        string itemCode = Convert.ToString(dt.GetValue("ItemCode", 0)).Trim();
                        string itemName = Convert.ToString(dt.GetValue("ItemName", 0)).Trim();
                        string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

                        string previousItemCode = GetTrimsCellValue(oMatrix, "CLITMCOD", row);

                        oMatrix.SetCellWithoutValidation(row, "CLITMCOD", itemCode);
                        oMatrix.SetCellWithoutValidation(row, "CLITMNAM", itemName);
                        oMatrix.SetCellWithoutValidation(row, "CLVERSN", version);

                        string selectedPriceList = GetTrimsComboValue(oMatrix, "CLPRILST", row);

                        if (!string.Equals(previousItemCode, itemCode, StringComparison.OrdinalIgnoreCase))
                        {
                            if (!string.IsNullOrWhiteSpace(selectedPriceList) && selectedPriceList != ManualPriceList)
                            {
                                ApplyTrimsRowPrice(oForm, row);
                            }
                            else
                            {
                                oMatrix.SetCellWithoutValidation(row, "CLPRICE", "");
                                CalculateTrimsRow(oForm, row, "CLPRICE");
                            }
                        }

                        oMatrix.FlushToDataSource();

                        if (row == oMatrix.VisualRowCount)
                        {
                            int previousRowCount = oMatrix.RowCount;

                            Global.GFunc.AddLineIfLastRowHasValue(oForm, "MTXTRMS", "@FIL_DR_PCSTA", "U_ITEMCODE");

                            if (oMatrix.RowCount > previousRowCount)
                            {
                                InitializeTrimsRow(oForm, oMatrix.RowCount);
                            }
                        }

                        RefreshTrimsMatrixEditability(oForm);

                        break;

                    // Unit of Measurement
                    case "CLUOM":

                        if (cflArg.ChooseFromListUID != "CFL_UOM")
                            return;
                        string uomCode = Convert.ToString(dt.GetValue("UomCode", 0)).Trim();
                        oMatrix.SetCellWithoutValidation(row, "CLUOM", uomCode);
                        break;

                    // Position
                    case "CLPOSTN":

                        if (cflArg.ChooseFromListUID != "CFL_POS")
                            return;

                        string positionCode =Convert.ToString(dt.GetValue("Code", 0)).Trim();
                        oMatrix.SetCellWithoutValidation( row, "CLPOSTN", positionCode);

                        break;

                    // Warehouse
                    case "CLWHSCOD":

                        if (cflArg.ChooseFromListUID != "CFL_OWHS")
                            return;

                        string whsCode =Convert.ToString(dt.GetValue("WhsCode", 0)).Trim();
                        oMatrix.SetCellWithoutValidation(row, "CLWHSCOD", whsCode);

                        break;

                    // Routing Stage
                    case "CLROUTE":

                        if (cflArg.ChooseFromListUID != "CFL_ORST")
                            return;
                        string routeCode =Convert.ToString(dt.GetValue("Code", 0)).Trim();
                        oMatrix.SetCellWithoutValidation(row, "CLROUTE", routeCode);

                        break;

                    default:
                        return;
                }

                oMatrix.FlushToDataSource();

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"Trims and Accessories CFL Selection Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        //private void MTXTRMS_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        //{
        //    BubbleEvent = true;

        //    try
        //    {
        //        if (pVal.Row <= 0)
        //            return;

        //        SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
        //        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
        //        SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
        //        string cflUID = cflArg.ChooseFromListUID;

        //        // Item Code CFL Filter
        //        if (cflUID == "CFL_ITM" && pVal.ColUID == "CLITMCOD")
        //        {
        //            SAPbouiCOM.ComboBox oCombo = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("CLTYPE").Cells.Item(pVal.Row).Specific;

        //            string itemType = oCombo.Selected == null ? "" : oCombo.Selected.Value.Trim();

        //            if (string.IsNullOrWhiteSpace(itemType))
        //            {
        //                Global.GFunc.ShowError("Please select Item Type first.");

        //                BubbleEvent = false;
        //                return;
        //            }

        //            SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);
        //            SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
        //            SAPbouiCOM.Condition oCon = oCons.Add();
        //            oCon.Alias = "ItemType";
        //            oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
        //            oCon.CondVal = itemType;
        //            oCFL.SetConditions(oCons);
        //        }

        //        // Position CFL Filter
        //        else if (cflUID == "CFL_POS" && pVal.ColUID == "CLPOSTN")
        //        {
        //            SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);
        //            SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
        //            SAPbouiCOM.Condition oCon = oCons.Add();
        //            oCon.Alias = "U_ACTIVE";
        //            oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
        //            oCon.CondVal = "Y";

        //            oCFL.SetConditions(oCons);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Global.GFunc.ShowError($"Trims and Accessories CFL Filter Error: {ex.Message}");

        //        BubbleEvent = false;
        //    }
        //}

        private void MTXTRMS_ChooseFromListBefore(object sboObject,SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (pVal.Row <= 0)
                    return;

                SAPbouiCOM.Form oForm =Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.Matrix oMatrix =(SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

                if (pVal.Row > oMatrix.RowCount)
                    return;

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg =(SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

                string cflUID = cflArg.ChooseFromListUID;
                // Item Type CFL Filter
                if (cflUID == "CFL_TYPE" && pVal.ColUID == "CLTYPE")
                {
                    BubbleEvent = FilterDistinctItemTypes(oForm);
                }


                // Item Code CFL Filter
                else if (cflUID == "CFL_ITM" && pVal.ColUID == "CLITMCOD")
                {
                    string itemType = ((SAPbouiCOM.EditText)oMatrix.Columns
                        .Item("CLTYPE").Cells.Item(pVal.Row).Specific)
                        .Value.Trim();

                    if (string.IsNullOrWhiteSpace(itemType))
                    {
                        Global.GFunc.ShowError("Please select Item Type first.");

                        BubbleEvent = false;
                        return;
                    }

                    SAPbouiCOM.ChooseFromList oCFL =
                        oForm.ChooseFromLists.Item(cflUID);

                    SAPbouiCOM.Conditions oCons =
                        new SAPbouiCOM.Conditions();

                    SAPbouiCOM.Condition oCon = oCons.Add();

                    oCon.Alias = "U_ITEMTYPE";
                    oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon.CondVal = itemType;

                    oCFL.SetConditions(oCons);
                }


                // Position CFL Filter
                else if (cflUID == "CFL_POS" && pVal.ColUID == "CLPOSTN")
                {
                    SAPbouiCOM.ChooseFromList oCFL =
                        oForm.ChooseFromLists.Item(cflUID);

                    SAPbouiCOM.Conditions oCons =
                        new SAPbouiCOM.Conditions();

                    SAPbouiCOM.Condition oCon = oCons.Add();

                    oCon.Alias = "U_ACTIVE";
                    oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon.CondVal = "Y";

                    oCFL.SetConditions(oCons);
                }
            }
            catch (Exception ex)
            {
                BubbleEvent = false;

                Global.GFunc.ShowError(
                    $"Trims and Accessories CFL Filter Error: {ex.Message}");
            }
        }

        //______________________________________________________________Matrix Validate__________________________________________

        private void MTXTRMS_ValidateBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (_isUpdatingTrims || pVal.Row <= 0)
                return;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                if (pVal.ColUID != "CLQTY" && pVal.ColUID != "CLWSTPER" && pVal.ColUID != "CLWSTQTY" && pVal.ColUID != "CLPRICE")
                    return;

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

                decimal value = GetTrimsNumericValue(oMatrix, pVal.ColUID, pVal.Row);

                if (value < 0)
                {
                    Global.GFunc.ShowError("Negative values are not allowed.");
                    BubbleEvent = false;
                    return;
                }

                if (pVal.ColUID == "CLWSTQTY")
                {
                    decimal qty = GetTrimsNumericValue(oMatrix, "CLQTY", pVal.Row);

                    if (qty <= 0 && value > 0)
                    {
                        Global.GFunc.ShowError("Quantity must be greater than zero before entering wastage quantity.");
                        BubbleEvent = false;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Trims Validation Error: {ex.Message}");
                BubbleEvent = false;
            }
        }

        private void MTXTRMS_ValidateAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (_isUpdatingTrims || pVal.Row <= 0 || !pVal.ItemChanged)
                return;

            if (pVal.ColUID != "CLQTY" && pVal.ColUID != "CLWSTPER" && pVal.ColUID != "CLWSTQTY" && pVal.ColUID != "CLPRICE")
                return;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                _isUpdatingTrims = true;

                CalculateTrimsRow(oForm, pVal.Row, pVal.ColUID);

                MTXTRMS.FlushToDataSource();
                SetTrimsUpdateMode(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Trims Calculation Error: {ex.Message}");
            }
            finally
            {
                _isUpdatingTrims = false;
            }
        }

        private void MTXFOB_ValidateBefore(object sboObject,SAPbouiCOM.SBOItemEventArg pVal,out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (pVal.ColUID != "CLFOB" || pVal.Row <= 0)
                return;

            try
            {
                SAPbouiCOM.Matrix oMatrix = MTXFOB;
                string fobText = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLFOB").Cells.Item(pVal.Row).Specific).Value.Trim();

                // Allow an empty row without generating another row.
                if (string.IsNullOrWhiteSpace(fobText))
                    return;

                if (!decimal.TryParse(fobText,NumberStyles.Number,CultureInfo.CurrentCulture,out decimal fobValue) || fobValue <= 0)
                {
                    Global.GFunc.ShowError( "FOB must be greater than zero.");
                    BubbleEvent = false;
                    return;
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError( $"FOB Validation Error: {ex.Message}");
                BubbleEvent = false;
            }
        }

        private void MTXFOB_ValidateAfter(object sboObject,SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (pVal.ColUID != "CLFOB" ||pVal.Row <= 0 ||!pVal.ActionSuccess ||!pVal.ItemChanged)
                return;

            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (oForm.Mode != SAPbouiCOM.BoFormMode.fm_ADD_MODE &&
                    oForm.Mode != SAPbouiCOM.BoFormMode.fm_OK_MODE &&
                    oForm.Mode != SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
                    return;

                SAPbouiCOM.Matrix oMatrix =(SAPbouiCOM.Matrix)oForm.Items.Item("MTXFOB").Specific;

                // Add a row only when the last row is edited.
                if (pVal.Row != oMatrix.VisualRowCount)
                    return;

                string fobText = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLFOB").Cells.Item(pVal.Row).Specific).Value.Trim();

                if (!decimal.TryParse(fobText,NumberStyles.Number,CultureInfo.CurrentCulture,out decimal fobValue) || fobValue <= 0)
                    return;

                oForm.Freeze(true);
                frozen = true;

                SAPbouiCOM.DBDataSource oDBDataSource =oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSFOB");

                // Preserve existing matrix values.
                oMatrix.FlushToDataSource();
                int newRowIndex = oDBDataSource.Size;
                // Create a new blank record.
                oDBDataSource.InsertRecord(newRowIndex);
                oDBDataSource.SetValue("LineId",newRowIndex,(newRowIndex + 1).ToString());

                oDBDataSource.SetValue("U_FOB", newRowIndex, "");
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();
                oDBDataSource.SetValue("U_VERSION", newRowIndex,version);

                // Refresh matrix.
                oMatrix.LoadFromDataSource();

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"FOB Row Addition Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }



        private void MTXTRMS_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (_isUpdatingTrims || pVal.Row <= 0 || !pVal.ItemChanged)
                return;

            if (pVal.ColUID != "CLSZCLAP" && pVal.ColUID != "CLPRILST")
                return;

            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (!CanModifyTrims(oForm))
                    return;

                _isUpdatingTrims = true;

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

                switch (pVal.ColUID)
                {
                    case "CLSZCLAP":
                        string applicability = GetTrimsComboValue(oMatrix, "CLSZCLAP", pVal.Row);

                        if (applicability == "N")
                        {
                            if (SizeColorApplicable.TryActivateExisting(oForm.UniqueID))
                            {
                                RestorePreviousSizeColorApplicability(oMatrix, pVal.Row);
                                Global.GFunc.ShowWarning("Please save or close the currently open Size/Color form before changing applicability to None.");
                                return;
                            }

                            int removedRows = RemoveTrimsSizeColorDetails(oForm, pVal.Row);

                            if (removedRows == -1)
                            {
                                RestorePreviousSizeColorApplicability(oMatrix, pVal.Row);
                                return;
                            }

                            oForm.Freeze(true);
                            frozen = true;

                            ApplyTrimsRowEditability(oMatrix, pVal.Row);
                            SetTrimsNumericValue(oMatrix, "CLQTY", pVal.Row, 0);
                            CalculateTrimsRow(oForm, pVal.Row, "CLQTY");

                            if (removedRows > 0)
                                Global.GFunc.ShowSuccess($"{removedRows} Size/Color detail records removed. You can now enter quantity manually.");
                        }
                        else
                        {
                            ApplyTrimsRowEditability(oMatrix, pVal.Row);
                        }
                        break;

                    case "CLPRILST":
                        ApplyTrimsRowPrice(oForm, pVal.Row);
                        break;
                }

                oMatrix.FlushToDataSource();
                SetTrimsUpdateMode(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Trims Combo Selection Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);

                _isUpdatingTrims = false;
            }
        }
        private void MTXTRMS_ComboSelectBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (_isUpdatingTrims || pVal.Row <= 0 || pVal.ColUID != "CLSZCLAP")
                    return;

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

                _previousSizeColorRow = pVal.Row;
                _previousSizeColorApplicability = GetTrimsComboValue(oMatrix, "CLSZCLAP", pVal.Row);
            }
            catch (Exception ex)
            {
                BubbleEvent = false;
                Global.GFunc.ShowError($"Size/Color Selection Error: {ex.Message}");
            }
        }

        //        _________________________________________________________User Define Function___________________________________________________________________________________________________________________________

        private void RestorePreviousSizeColorApplicability(SAPbouiCOM.Matrix oMatrix, int row)
        {
            if (_previousSizeColorRow != row || string.IsNullOrWhiteSpace(_previousSizeColorApplicability))
                throw new Exception("Unable to restore the previous Size/Color applicability.");

            SAPbouiCOM.ComboBox oCombo = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("CLSZCLAP").Cells.Item(row).Specific;
            oCombo.Select(_previousSizeColorApplicability, SAPbouiCOM.BoSearchKey.psk_ByValue);

            ApplyTrimsRowEditability(oMatrix, row);
            oMatrix.FlushToDataSource();
        }

        private int RemoveTrimsSizeColorDetails(SAPbouiCOM.Form oForm, int parentRow)
        {
            SAPbouiCOM.Matrix oTrimsMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
            SAPbouiCOM.Matrix oDetailMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTMTRM").Specific;
            SAPbouiCOM.DBDataSource oTrimsDS = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTA");
            SAPbouiCOM.DBDataSource oDetailsDS = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTASC");

            oTrimsMatrix.FlushToDataSource();
            oDetailMatrix.FlushToDataSource();

            int parentIndex = parentRow - 1;

            if (parentIndex < 0 || parentIndex >= oTrimsDS.Size)
                throw new Exception("Invalid Trims row.");

            string parentLineId = oTrimsDS.GetValue("LineId", parentIndex).Trim();
            string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

            if (!int.TryParse(parentLineId, out int selectedLineId) || selectedLineId <= 0)
                throw new Exception("Invalid Trims Line ID.");

            List<int> matchingRows = new List<int>();

            for (int i = 0; i < oDetailsDS.Size; i++)
            {
                string baseLine = oDetailsDS.GetValue("U_BASELINE", i).Trim();
                string detailVersion = oDetailsDS.GetValue("U_VERSION", i).Trim();

                bool sameLine = int.TryParse(baseLine, out int existingLineId) && existingLineId == selectedLineId;
                bool sameVersion = detailVersion == version;

                if (!sameVersion && int.TryParse(detailVersion, out int v1) && int.TryParse(version, out int v2))
                    sameVersion = v1 == v2;

                if (sameLine && sameVersion)
                    matchingRows.Add(i);
            }

            if (matchingRows.Count == 0)
                return 0;

            int result = Application.SBO_Application.MessageBox(
                $"This Trims row contains {matchingRows.Count} Size/Color detail records.\n\nChanging applicability to None will remove these records and reset the quantity to zero.\n\nDo you want to continue?",
                1, "Yes", "No");

            if (result != 1)
                return -1;

            for (int i = matchingRows.Count - 1; i >= 0; i--)
                oDetailsDS.RemoveRecord(matchingRows[i]);

            oDetailMatrix.LoadFromDataSource();
            return matchingRows.Count;
        }

        private string GetParentTrimsLineId(SAPbouiCOM.Form oForm, int row)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
            oMatrix.FlushToDataSource();

            SAPbouiCOM.DBDataSource oDataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTA");
            int index = row - 1;

            if (index < 0 || index >= oDataSource.Size)
                return "";

            return oDataSource.GetValue("LineId", index).Trim();
        }

        private void CalculateHeaderTotalQuantity(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.EditText oOrderQty = (SAPbouiCOM.EditText)oForm.Items.Item("ETODRQTY").Specific;
            SAPbouiCOM.EditText oTolerance = (SAPbouiCOM.EditText)oForm.Items.Item("ETOLRNCE").Specific;
            SAPbouiCOM.EditText oTotalQty = (SAPbouiCOM.EditText)oForm.Items.Item("ETTLQTY").Specific;

            decimal orderQty = string.IsNullOrWhiteSpace(oOrderQty.Value) ? 0 : decimal.Parse(oOrderQty.Value, CultureInfo.CurrentCulture);
            decimal toleranceRate = string.IsNullOrWhiteSpace(oTolerance.Value) ? 0 : decimal.Parse(oTolerance.Value, CultureInfo.CurrentCulture);

            decimal totalQty = orderQty + (orderQty * toleranceRate / 100);

            oTotalQty.Value = totalQty.ToString("0.######", CultureInfo.CurrentCulture);
        }
        private static int GetTrimsColumnIndex(SAPbouiCOM.Matrix oMatrix, string columnUID)
        {
            for (int i = 1; i <= oMatrix.Columns.Count; i++)
            {
                if (oMatrix.Columns.Item(i).UniqueID == columnUID)
                    return i;
            }

            throw new Exception($"Matrix column '{columnUID}' not found.");
        }

        private static string GetTrimsCellValue(SAPbouiCOM.Matrix oMatrix, string columnUID, int row)
        {
            SAPbouiCOM.EditText oEdit = (SAPbouiCOM.EditText)oMatrix.Columns.Item(columnUID).Cells.Item(row).Specific;
            return oEdit.Value.Trim();
        }

        private static decimal GetTrimsNumericValue(SAPbouiCOM.Matrix oMatrix, string columnUID, int row)
        {
            string value = GetTrimsCellValue(oMatrix, columnUID, row);

            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal result))
                throw new Exception($"Invalid numeric value in column '{columnUID}', row {row}.");

            return result;
        }
        private static string GetTrimsComboValue(SAPbouiCOM.Matrix oMatrix, string columnUID, int row)
        {
            SAPbouiCOM.ComboBox oCombo = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item(columnUID).Cells.Item(row).Specific;
            return oCombo.Selected == null ? "" : oCombo.Selected.Value.Trim();
        }

        private static void SetTrimsNumericValue(SAPbouiCOM.Matrix oMatrix, string columnUID, int row, decimal value)
        {
            oMatrix.SetCellWithoutValidation(row, columnUID, value.ToString("0.######", CultureInfo.CurrentCulture));
        }

        private static bool CanModifyTrims(SAPbouiCOM.Form oForm)
        {
            return oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE ||
                   oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE ||
                   oForm.Mode == SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
        }
        private static void SetTrimsUpdateMode(SAPbouiCOM.Form oForm)
        {
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
        }

        private static void ApplyTrimsRowEditability(SAPbouiCOM.Matrix oMatrix, int row)
        {
            if (row <= 0 || row > oMatrix.RowCount)
                return;

            string applicability = GetTrimsComboValue(oMatrix, "CLSZCLAP", row);
            int qtyColumn = GetTrimsColumnIndex(oMatrix, "CLQTY");

            bool isQtyEditable = applicability == "N" || string.IsNullOrWhiteSpace(applicability);

            oMatrix.CommonSetting.SetCellEditable(row, qtyColumn, isQtyEditable);
        }

        public static void InitializeTrimsRow(SAPbouiCOM.Form oForm, int row)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

            if (row <= 0 || row > oMatrix.RowCount)
                return;

            oMatrix.SetCellWithoutValidation(row, "CLSZCLAP", "N");
            oMatrix.SetCellWithoutValidation(row, "CLPRILST", ManualPriceList);

            SetTrimsNumericValue(oMatrix, "CLQTY", row, 0);
            SetTrimsNumericValue(oMatrix, "CLWSTPER", row, 0);
            SetTrimsNumericValue(oMatrix, "CLWSTQTY", row, 0);
            SetTrimsNumericValue(oMatrix, "CLTOLQTY", row, 0);
            SetTrimsNumericValue(oMatrix, "CLTTLQTY", row, 0);
            SetTrimsNumericValue(oMatrix, "CLPRICE", row, 0);
            SetTrimsNumericValue(oMatrix, "CLAMT", row, 0);

            ApplyTrimsRowEditability(oMatrix, row);
            oMatrix.FlushToDataSource();
        }

        internal static void CalculateTrimsRow(SAPbouiCOM.Form oForm, int row, string changedColumn)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

            if (row <= 0 || row > oMatrix.RowCount)
                return;

            decimal qty = GetTrimsNumericValue(oMatrix, "CLQTY", row);
            decimal wastagePer = GetTrimsNumericValue(oMatrix, "CLWSTPER", row);
            decimal wastageQty = GetTrimsNumericValue(oMatrix, "CLWSTQTY", row);
            decimal price = GetTrimsNumericValue(oMatrix, "CLPRICE", row);

            string toleranceText = ((SAPbouiCOM.EditText)oForm.Items.Item("ETOLRNCE").Specific).Value.Trim();
            decimal toleranceRate = string.IsNullOrWhiteSpace(toleranceText) ? 0 : decimal.Parse(toleranceText, CultureInfo.CurrentCulture);

            // Calculate wastage based on the changed column
            if (changedColumn == "CLWSTQTY")
            {
                wastagePer = qty > 0 ? wastageQty * 100 / qty : 0;
                SetTrimsNumericValue(oMatrix, "CLWSTPER", row, wastagePer);
            }
            else if (changedColumn == "CLWSTPER" || changedColumn == "CLQTY")
            {
                wastageQty = qty * wastagePer / 100;
                SetTrimsNumericValue(oMatrix, "CLWSTQTY", row, wastageQty);
            }

            // Calculate tolerance quantity
            decimal toleranceQty = qty * toleranceRate / 100;

            // Calculate total quantity
            decimal totalQty = qty + wastageQty + toleranceQty;

            // Calculate total amount
            decimal amount = totalQty * price;

            SetTrimsNumericValue(oMatrix, "CLTOLQTY", row, toleranceQty);
            SetTrimsNumericValue(oMatrix, "CLTTLQTY", row, totalQty);
            SetTrimsNumericValue(oMatrix, "CLAMT", row, amount);
        }

        internal static void UpdateTrimsQuantityFromSubForm(SAPbouiCOM.Form oForm, int row, string parentLineId, decimal totalQuantity)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
            SAPbouiCOM.DBDataSource oDataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSTA");

            if (row <= 0 || row > oMatrix.RowCount)
                throw new Exception("Invalid Trims matrix row.");

            oMatrix.FlushToDataSource();

            int rowIndex = row - 1;

            if (rowIndex >= oDataSource.Size || oDataSource.GetValue("LineId", rowIndex).Trim() != parentLineId)
                throw new Exception("Trims Line ID mismatch. Quantity cannot be updated.");

            SetTrimsNumericValue(oMatrix, "CLQTY", row, totalQuantity);
            CalculateTrimsRow(oForm, row, "CLQTY");
            oMatrix.FlushToDataSource();

            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;
        }

        public static void RefreshTrimsMatrixEditability(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

            for (int row = 1; row <= oMatrix.RowCount; row++)
            {
                ApplyTrimsRowEditability(oMatrix, row);
            }
        }

        private void RecalculateAllTrimsRows(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

            for (int row = 1; row <= oMatrix.RowCount; row++)
            {
                string itemCode = GetTrimsCellValue(oMatrix, "CLITMCOD", row);

                if (string.IsNullOrWhiteSpace(itemCode))
                    continue;

                CalculateTrimsRow(oForm, row, "ETOLRNCE");
            }

            oMatrix.FlushToDataSource();
            SetTrimsUpdateMode(oForm);
        }

        private bool FilterDistinctItemTypes(SAPbouiCOM.Form oForm)
        {
            SAPbobsCOM.Recordset oRS = null;

            try
            {
                string query = @"
                        SELECT
                            MIN(""ItemCode"") AS ""ItemCode"",
                            ""U_ITEMTYPE""
                        FROM ""OITM""
                        WHERE IFNULL(TRIM(""U_ITEMTYPE""), '') <> ''
                        GROUP BY ""U_ITEMTYPE""
                        ORDER BY ""U_ITEMTYPE""";

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(
                    SAPbobsCOM.BoObjectTypes.BoRecordset);

                oRS.DoQuery(query);

                if (oRS.RecordCount == 0)
                {
                    Global.GFunc.ShowError("No Item Types found in Item Master Data.");
                    return false;
                }

                SAPbouiCOM.ChooseFromList oCFL =
                    oForm.ChooseFromLists.Item("CFL_TYPE");

                SAPbouiCOM.Conditions oCons =
                    new SAPbouiCOM.Conditions();

                SAPbouiCOM.Condition previousCondition = null;

                while (!oRS.EoF)
                {
                    string itemCode = Convert.ToString(
                        oRS.Fields.Item("ItemCode").Value).Trim();

                    if (!string.IsNullOrWhiteSpace(itemCode))
                    {
                        if (previousCondition != null)
                        {
                            previousCondition.Relationship =
                                SAPbouiCOM.BoConditionRelationship.cr_OR;
                        }

                        SAPbouiCOM.Condition oCon = oCons.Add();

                        oCon.Alias = "ItemCode";
                        oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                        oCon.CondVal = itemCode;

                        previousCondition = oCon;
                    }

                    oRS.MoveNext();
                }

                if (previousCondition == null)
                {
                    Global.GFunc.ShowError("No valid Item Types found.");
                    return false;
                }

                oCFL.SetConditions(oCons);

                return true;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"Item Type CFL Filter Error: {ex.Message}");

                return false;
            }
            finally
            {
                if (oRS != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
            }
        }
        public static void LoadTrimsPriceLists(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;
            SAPbouiCOM.Column oColumn = oMatrix.Columns.Item("CLPRILST");

            string query = @"SELECT '-1' AS ""ListNum"", 'Default' AS ""ListName"" FROM DUMMY
                    UNION ALL
                    SELECT TO_NVARCHAR(""ListNum""), ""ListName"" FROM ""OPLN""
                    ORDER BY ""ListNum""";

            Global.GFunc.setMatrixComboBoxValue(oColumn, query);

            oColumn.DisplayDesc = true;
        }

        private decimal? GetTrimsItemPrice(string itemCode, string priceList)
        {
            SAPbobsCOM.Recordset oRS = null;

            try
            {
                if (string.IsNullOrWhiteSpace(itemCode))
                    return null;

                if (!int.TryParse(priceList, out int listNum) || listNum < 0)
                    return null;

                string safeItemCode = itemCode.Replace("'", "''");

                string query = $@"SELECT ""Price"", ""Currency""
                         FROM ""ITM1""
                         WHERE ""ItemCode"" = '{safeItemCode}'
                         AND ""PriceList"" = {listNum}";

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);

                if (oRS.EoF)
                    return null;

                return Convert.ToDecimal(oRS.Fields.Item("Price").Value);
            }
            finally
            {
                if (oRS != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
            }
        }

        private void ApplyTrimsRowPrice(SAPbouiCOM.Form oForm, int row)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXTRMS").Specific;

            string itemCode = GetTrimsCellValue(oMatrix, "CLITMCOD", row);
            string priceList = GetTrimsComboValue(oMatrix, "CLPRILST", row);

            if (string.IsNullOrWhiteSpace(priceList) || priceList == ManualPriceList)
            {
                oMatrix.SetCellWithoutValidation(row, "CLPRICE", "");
            }
            else if (string.IsNullOrWhiteSpace(itemCode))
            {
                oMatrix.SetCellWithoutValidation(row, "CLPRICE", "");
                Global.GFunc.ShowWarning("Please select an Item Code first.");
            }
            else
            {
                decimal? price = GetTrimsItemPrice(itemCode, priceList);

                if (price.HasValue)
                {
                    SetTrimsNumericValue(oMatrix, "CLPRICE", row, price.Value);
                }
                else
                {
                    oMatrix.SetCellWithoutValidation(row, "CLPRICE", "");
                    Global.GFunc.ShowWarning($"No price found for Item '{itemCode}' in the selected Price List.");
                }
            }

            CalculateTrimsRow(oForm, row, "CLPRICE");
        }

        private void CalculateMatrixTotal(SAPbouiCOM.Form oForm, string matrixUID, string columnUID, string totalFieldUID)
        {
            try
            {
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item(matrixUID).Specific;
                SAPbouiCOM.EditText oTotalField = (SAPbouiCOM.EditText)oForm.Items.Item(totalFieldUID).Specific;

                decimal total = 0;

                for (int i = 1; i <= oMatrix.RowCount; i++)
                {
                    string value = ((SAPbouiCOM.EditText)oMatrix.Columns.Item(columnUID).Cells.Item(i).Specific).Value.Trim();

                    if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal amount))
                        total += amount;
                }

                oTotalField.Value = total.ToString("0.00", CultureInfo.CurrentCulture);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Matrix Total Calculation Error: {ex.Message}");
            }
        }

        private void LoadProcessCosting(SAPbouiCOM.Form oForm)
        {
            SAPbobsCOM.Recordset oRS = null;
            bool frozen = false;

            try
            {
                string styleCode = ((SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLCD").Specific).Value.Trim();
                string totalQtyText = ((SAPbouiCOM.EditText)oForm.Items.Item("ETTLQTY").Specific).Value.Trim();
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

                if (string.IsNullOrWhiteSpace(styleCode))
                {
                    Global.GFunc.ShowError("Please select a Style Code first.");
                    return;
                }

                if (!decimal.TryParse(totalQtyText, out decimal totalQty) || totalQty <= 0)
                {
                    Global.GFunc.ShowError("Please enter a valid Total Quantity greater than zero.");
                    return;
                }

                string safeStyleCode = styleCode.Replace("'", "''");

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                string masterQuery = $@"
                                    SELECT C.""DocEntry"", C.""DocNum""
                                    FROM ""@FIL_DH_OPSM"" O
                                    INNER JOIN ""@FIL_DH_CPM"" C ON C.""U_BRAND"" = O.""U_BRAND""
                                        AND C.""U_PRDGRP"" = O.""U_PRGROUP""
                                        AND C.""U_RSTGECODE"" = O.""U_ROUTESTAGE""
                                    WHERE O.""U_STYLECODE"" = '{safeStyleCode}'
                                    ORDER BY C.""DocEntry"" DESC";

                oRS.DoQuery(masterQuery);

                if (oRS.RecordCount == 0)
                {
                    Global.GFunc.ShowError($"No CPM Master found for Style '{styleCode}'. Please configure the CPM Master first.");
                    return;
                }

                if (oRS.RecordCount > 1)
                {
                    Global.GFunc.ShowError($"Multiple CPM Masters found for Style '{styleCode}'. Please verify the Brand, Product Group and Route Stage configuration.");
                    return;
                }

                int cpmDocEntry = Convert.ToInt32(oRS.Fields.Item("DocEntry").Value);

                string qtyQuery = $@"
                                    SELECT ""LineId"", ""U_MINQTY"", ""U_MAXQTY""
                                    FROM ""@FIL_DR_CPMD""
                                    WHERE ""DocEntry"" = {cpmDocEntry}
                                        AND {totalQty.ToString(System.Globalization.CultureInfo.InvariantCulture)} BETWEEN ""U_MINQTY"" AND ""U_MAXQTY""
                                    ORDER BY ""LineId""";

                oRS.DoQuery(qtyQuery);

                if (oRS.RecordCount == 0)
                {
                    Global.GFunc.ShowError($"No CPM quantity range found for Total Quantity {totalQty:0.####}. Please check the Min Qty and Max Qty configuration in CPM Master.");
                    return;
                }

                if (oRS.RecordCount > 1)
                {
                    Global.GFunc.ShowError($"Multiple CPM quantity ranges match Total Quantity {totalQty:0.####}. Please correct the overlapping quantity ranges in CPM Master.");
                    return;
                }

                int cpmLineId = Convert.ToInt32(oRS.Fields.Item("LineId").Value);

                string processQuery = $@"
                                        SELECT
                                            S.""LineId"" AS ""StageLineId"",
                                            S.""U_STAGECODE"" AS ""StageCode"",
                                            S.""U_STAGENAME"" AS ""StageName"",
                                            S.""U_SAM"" AS ""SAMValue"",
                                            R.""U_SAMCODE"" AS ""SAMRangeCode"",
                                            CASE UPPER(TRIM(IFNULL(R.""U_SAMCODE"", '')))
                                                WHEN 'SAM RANGE 1' THEN D.""U_CPM1""
                                                WHEN 'SAM RANGE 2' THEN D.""U_CPM2""
                                                WHEN 'SAM RANGE 3' THEN D.""U_CPM3""
                                                WHEN 'SAM RANGE 4' THEN D.""U_CPM4""
                                                WHEN 'SAM RANGE 5' THEN D.""U_CPM5""
                                                WHEN 'SAM RANGE 6' THEN D.""U_CPM6""
                                                WHEN 'SAM RANGE 7' THEN D.""U_CPM7""
                                                WHEN 'SAM RANGE 8' THEN D.""U_CPM8""
                                                WHEN 'SAM RANGE 9' THEN D.""U_CPM9""
                                                WHEN 'SAM RANGE 10' THEN D.""U_CPM10""
                                                ELSE NULL
                                            END AS ""CPMValue""
                                        FROM ""@FIL_MR_SAM"" S
                                        LEFT JOIN ""@FIL_DR_SAMRNG"" R ON R.""DocEntry"" = {cpmDocEntry}
                                            AND S.""U_SAM"" BETWEEN R.""U_SAMFROM"" AND R.""U_SAMTO""
                                        INNER JOIN ""@FIL_DR_CPMD"" D ON D.""DocEntry"" = {cpmDocEntry}
                                            AND D.""LineId"" = {cpmLineId}
                                        WHERE S.""Code"" = '{safeStyleCode}'
                                        ORDER BY S.""LineId""";

                oRS.DoQuery(processQuery);

                if (oRS.RecordCount == 0)
                {
                    Global.GFunc.ShowError($"No SAM stage data found for Style '{styleCode}'. Please configure the SAM Master first.");
                    return;
                }

                List<Tuple<string, string, string, string>> processRows = new List<Tuple<string, string, string, string>>();
                HashSet<string> processedStages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                while (!oRS.EoF)
                {
                    string stageLineId = Convert.ToString(oRS.Fields.Item("StageLineId").Value).Trim();
                    string stageCode = Convert.ToString(oRS.Fields.Item("StageCode").Value).Trim();
                    string stageName = Convert.ToString(oRS.Fields.Item("StageName").Value).Trim();
                    string samText = Convert.ToString(oRS.Fields.Item("SAMValue").Value).Trim();
                    string samRangeCode = Convert.ToString(oRS.Fields.Item("SAMRangeCode").Value).Trim();
                    object cpmObject = oRS.Fields.Item("CPMValue").Value;

                    if (string.IsNullOrWhiteSpace(stageCode) || string.IsNullOrWhiteSpace(stageName))
                    {
                        Global.GFunc.ShowError($"Stage Code or Stage Name is missing in SAM Master at Line {stageLineId}.");
                        return;
                    }

                    if (!decimal.TryParse(samText, out decimal samValue))
                    {
                        Global.GFunc.ShowError($"Invalid SAM value for Stage '{stageName}' ({stageCode}).");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(samRangeCode))
                    {
                        Global.GFunc.ShowError($"No SAM Range found for Stage '{stageName}' ({stageCode}), SAM {samValue:0.####}. Please configure the corresponding SAM Range in CPM Master.");
                        return;
                    }

                    if (!processedStages.Add(stageLineId))
                    {
                        Global.GFunc.ShowError($"Multiple SAM Ranges match Stage '{stageName}' ({stageCode}), SAM {samValue:0.####}. Please correct the overlapping SAM Ranges in CPM Master.");
                        return;
                    }

                    if (cpmObject == null || cpmObject == DBNull.Value || !decimal.TryParse(Convert.ToString(cpmObject), out decimal cpmValue))
                    {
                        Global.GFunc.ShowError($"Invalid or missing CPM value for Stage '{stageName}' ({stageCode}) in {samRangeCode}.");
                        return;
                    }

                    processRows.Add(Tuple.Create(stageCode, stageName, samValue.ToString(), cpmValue.ToString()));
                    oRS.MoveNext();
                }

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXPRCST").Specific;
                SAPbouiCOM.DBDataSource oDBDataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSPRCST");

                oForm.Freeze(true);
                frozen = true;

                oMatrix.Clear();
                oDBDataSource.Clear();

                for (int i = 0; i < processRows.Count; i++)
                {
                    oDBDataSource.InsertRecord(i);
                    oDBDataSource.SetValue("LineId", i, (i + 1).ToString());
                    oDBDataSource.SetValue("U_STAGECODE", i, processRows[i].Item1);
                    oDBDataSource.SetValue("U_STAGENAME", i, processRows[i].Item2);
                    oDBDataSource.SetValue("U_SAM", i, processRows[i].Item3);
                    oDBDataSource.SetValue("U_CPM", i, processRows[i].Item4);
                    oDBDataSource.SetValue("U_VERSION", i, version);
                }

                oMatrix.LoadFromDataSource();
                oMatrix.AutoResizeColumns();

                CalculateMatrixTotal(oForm, "MTXPRCST", "CLCOST", "ETLPRCST");

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                Global.GFunc.ShowSuccess($"{processRows.Count} Process Costing stages loaded successfully.");
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Load Process Costing Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);

                if (oRS != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
            }
        }



        private void LoadCostElements(SAPbouiCOM.Form oForm)
        {
            SAPbobsCOM.Recordset oRS = null;
            bool frozen = false;

            try
            {
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCSTEL").Specific;
                SAPbouiCOM.DBDataSource oDBDataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSELCST");
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();

                string query = @"SELECT ""Code"", ""Name"" FROM ""@FIL_MH_CSTELEMT"" WHERE ""U_ACTIVE"" = 'Y' ORDER BY ""Code""";

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);

                if (oRS.RecordCount == 0)
                {
                    Global.GFunc.ShowWarning("No active Cost Elements found.");
                    return;
                }

                Dictionary<string, string> existingAmounts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                HashSet<string> activeCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                while (!oRS.EoF)
                {
                    string code = Convert.ToString(oRS.Fields.Item("Code").Value).Trim();

                    if (!string.IsNullOrWhiteSpace(code))
                        activeCodes.Add(code);

                    oRS.MoveNext();
                }

                oMatrix.FlushToDataSource();

                for (int i = 0; i < oDBDataSource.Size; i++)
                {
                    string code = oDBDataSource.GetValue("U_COSTECODE", i).Trim();
                    string amount = oDBDataSource.GetValue("U_AMOUNT", i).Trim();

                    if (string.IsNullOrWhiteSpace(code))
                        continue;

                    if (existingAmounts.ContainsKey(code))
                    {
                        Global.GFunc.ShowError($"Duplicate Cost Element Code '{code}' found. Please resolve the duplicate before loading.");
                        return;
                    }

                    existingAmounts.Add(code, amount);
                }

                List<string> removedCodes = existingAmounts.Keys.Where(code => !activeCodes.Contains(code)).ToList();
                List<string> removedWithAmount = removedCodes.Where(code => decimal.TryParse(existingAmounts[code], out decimal amount) && amount != 0).ToList();

                if (removedWithAmount.Count > 0)
                {
                    string removedList = string.Join(", ", removedWithAmount);

                    int result = Application.SBO_Application.MessageBox(
                        $"The following inactive Cost Elements contain existing amounts:\n\n{removedList}\n\nProceeding will remove these Cost Elements and their amounts when the document is saved.\n\nDo you want to continue?",
                        1, "Yes", "No");

                    if (result != 1)
                        return;
                }

                oForm.Freeze(true);
                frozen = true;

                oMatrix.Clear();
                oDBDataSource.Clear();

                oRS.MoveFirst();

                int row = 0;

                while (!oRS.EoF)
                {
                    string code = Convert.ToString(oRS.Fields.Item("Code").Value).Trim();
                    string name = Convert.ToString(oRS.Fields.Item("Name").Value).Trim();

                    if (string.IsNullOrWhiteSpace(code))
                    {
                        oRS.MoveNext();
                        continue;
                    }

                    oDBDataSource.InsertRecord(row);

                    oDBDataSource.SetValue("LineId", row, (row + 1).ToString());
                    oDBDataSource.SetValue("U_COSTECODE", row, code);
                    oDBDataSource.SetValue("U_COSTENAME", row, name);
                    oDBDataSource.SetValue("U_AMOUNT", row, existingAmounts.ContainsKey(code) ? existingAmounts[code] : "0");
                    oDBDataSource.SetValue("U_VERSION", row, version);

                    row++;
                    oRS.MoveNext();
                }

                oMatrix.LoadFromDataSource();

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                Global.GFunc.ShowSuccess($"{row} Cost Elements loaded successfully.");
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Load Cost Elements Error: {ex.Message}");
            }
            finally
            {
                if (frozen)
                    oForm.Freeze(false);

                if (oRS != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
            }
        }


        private void LoadOtherCostParameters(SAPbouiCOM.Form oForm, string customerCode)
        {
            SAPbobsCOM.Recordset oRS = null;
            bool frozen = false;

            try
            {
                if (string.IsNullOrWhiteSpace(customerCode))
                    return;

                string safeCustomerCode = customerCode.Replace("'", "''");
                string version = ((SAPbouiCOM.EditText)oForm.Items.Item("ETVERSON").Specific).Value.Trim();
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXOTCST").Specific;
                SAPbouiCOM.DBDataSource oDBDataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_PCSOTCST");

                string query = $@"
                                SELECT
                                    R.""U_PRMCODE"",
                                    R.""U_BASEDON"",
                                    R.""U_EDITABLE"",
                                    R.""U_PRCNTG"",
                                    R.""U_VALUE""
                                FROM ""@FIL_MH_CSOTHCST"" H
                                INNER JOIN ""@FIL_MR_CSOTHCST"" R ON H.""Code"" = R.""Code""
                                WHERE H.""Code"" = '{safeCustomerCode}'
                                AND IFNULL(R.""U_PRMCODE"", '') <> ''
                                ORDER BY R.""LineId""";

                oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);

                if (oRS.RecordCount == 0)
                {
                    oForm.Freeze(true);
                    frozen = true;

                    oMatrix.Clear();
                    oDBDataSource.Clear();

                    Global.GFunc.ShowError($"No Other Cost Parameters found for customer '{customerCode}'.");
                    return;
                }

                oForm.Freeze(true);
                frozen = true;

                oMatrix.Clear();
                oDBDataSource.Clear();

                int row = 0;

                while (!oRS.EoF)
                {
                    oDBDataSource.InsertRecord(row);

                    oDBDataSource.SetValue("LineId", row, (row + 1).ToString());
                    oDBDataSource.SetValue("U_PARAMTR", row, Convert.ToString(oRS.Fields.Item("U_PRMCODE").Value).Trim());
                    oDBDataSource.SetValue("U_BASEDON", row, Convert.ToString(oRS.Fields.Item("U_BASEDON").Value).Trim());
                    oDBDataSource.SetValue("U_EDITABLE", row, Convert.ToString(oRS.Fields.Item("U_EDITABLE").Value).Trim());
                    oDBDataSource.SetValue("U_PRCNTG", row, Convert.ToString(oRS.Fields.Item("U_PRCNTG").Value).Trim());
                    oDBDataSource.SetValue("U_VALUE", row, Convert.ToString(oRS.Fields.Item("U_VALUE").Value).Trim());
                    oDBDataSource.SetValue("U_VERSION", row, version);

                    row++;
                    oRS.MoveNext();
                }

                oMatrix.LoadFromDataSource();
                RefreshOtherCostMatrixEditability(oForm);

                Application.SBO_Application.StatusBar.SetText($"{row} Other Cost Parameters loaded successfully.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Load Other Cost Parameters Error: {ex.Message}");
            }
            finally
            {
                if (frozen)
                    oForm.Freeze(false);

                if (oRS != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRS);
            }
        }

        private void RefreshOtherCostMatrixEditability(SAPbouiCOM.Form oForm)
        {
            try
            {
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXOTCST").Specific;

                int paramColumn = GetOtherCostColumnIndex(oMatrix, "CLPARAM");
                int basedOnColumn = GetOtherCostColumnIndex(oMatrix, "CLBASDON");
                int editableColumn = GetOtherCostColumnIndex(oMatrix, "CLEDITBL");
                int percentageColumn = GetOtherCostColumnIndex(oMatrix, "CLPERCN");
                int valueColumn = GetOtherCostColumnIndex(oMatrix, "CLVALUE");
                int versionColumn = GetOtherCostColumnIndex(oMatrix, "CLVERSN");

                for (int row = 1; row <= oMatrix.RowCount; row++)
                {
                    string basedOn = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLBASDON").Cells.Item(row).Specific).Value.Trim();
                    string editable = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("CLEDITBL").Cells.Item(row).Specific).Value.Trim();

                    bool isEditable = editable.Equals("Y", StringComparison.OrdinalIgnoreCase);
                    bool isPercentage = basedOn.Equals("P", StringComparison.OrdinalIgnoreCase) || basedOn.Equals("Percentage", StringComparison.OrdinalIgnoreCase);
                    bool isValue = basedOn.Equals("V", StringComparison.OrdinalIgnoreCase) || basedOn.Equals("Value", StringComparison.OrdinalIgnoreCase);

                    bool enablePercentage = isEditable && isPercentage;
                    bool enableValue = isEditable && isValue;

                    oMatrix.CommonSetting.SetCellEditable(row, paramColumn, false);
                    oMatrix.CommonSetting.SetCellEditable(row, basedOnColumn, false);
                    oMatrix.CommonSetting.SetCellEditable(row, editableColumn, false);
                    oMatrix.CommonSetting.SetCellEditable(row, percentageColumn, enablePercentage);
                    oMatrix.CommonSetting.SetCellEditable(row, valueColumn, enableValue);
                    oMatrix.CommonSetting.SetCellEditable(row, versionColumn, false);
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Refresh Other Cost Matrix Editability Error: {ex.Message}");
            }
        }

        private int GetOtherCostColumnIndex(SAPbouiCOM.Matrix oMatrix, string columnUID)
        {
            for (int i = 1; i <= oMatrix.Columns.Count; i++)
            {
                if (oMatrix.Columns.Item(i).UniqueID == columnUID)
                    return i;
            }

            throw new Exception($"Matrix column '{columnUID}' not found.");
        }




        //_________________________________________________________________________Form Resize ______________________________________________
        private void Form_ResizeAfter(SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                oForm.Freeze(true);
                frozen = true;

                // Original B1F: form = 1014 x 470, folder container Item_34 = 976 x 277.
                SAPbouiCOM.Item tabArea = oForm.Items.Item("Item_34");
                tabArea.Width = Math.Max(760, oForm.Width - 38);

                // Reserve space for the Add/Cancel buttons and Remarks (outside the tab).
                // ClientHeight excludes the window title bar; Height does not.
                int footerHeight = Math.Max(oForm.Items.Item("ETREMRKS").Height, oForm.Items.Item("1").Height);
                int footerTop = oForm.ClientHeight - footerHeight - 12;
                tabArea.Height = Math.Max(210, footerTop - tabArea.Top - 6);

                int areaLeft = tabArea.Left;
                int areaTop = tabArea.Top;
                int areaRight = areaLeft + tabArea.Width;
                int areaBottom = areaTop + tabArea.Height;
                int widthDifference = tabArea.Width - 976;

                // The first row: FOB + Color.
                int fobLeft = areaLeft + 17;
                int matrixTop = areaTop + 32;
                int rowHeight = Math.Max(45, (int)Math.Round(tabArea.Height * 61.0 / 277.0));
                int fobWidth = Math.Max(120, 150 + (int)Math.Round(widthDifference * 0.20));
                int colorBoundary = areaRight - 287;
                int fobColorGap = tabArea.Width >= 850 ? 64 : 25;
                int colorRightGap = tabArea.Width >= 850 ? 129 : 50;
                int colorLeft = fobLeft + fobWidth + fobColorGap;
                int colorWidth = colorBoundary - colorRightGap - colorLeft;

                SAPbouiCOM.Item fobItem = oForm.Items.Item("MTXFOB");
                fobItem.Left = fobLeft;
                fobItem.Top = matrixTop;
                fobItem.Width = fobWidth;
                fobItem.Height = rowHeight;

                SAPbouiCOM.Item colorItem = oForm.Items.Item("MTXCOLOR");
                colorItem.Left = colorLeft;
                colorItem.Top = matrixTop - 1;
                colorItem.Width = colorWidth;
                colorItem.Height = rowHeight + 1;

                //oForm.Items.Item("STFOB").Left = fobLeft;
                //oForm.Items.Item("STFOB").Top = areaTop + 25;
                //oForm.Items.Item("STCOLOR").Left = colorLeft + 3;
                //oForm.Items.Item("STCOLOR").Top = areaTop + 24;
                // FOB Label

                SAPbouiCOM.Item fobLabel = oForm.Items.Item("STFOB");
                fobLabel.Left = fobLeft;
                fobLabel.Top = areaTop + 15;

                // New FOB Button
                SAPbouiCOM.Item addFOBButton = oForm.Items.Item("BTNADFOB");

                // Align the button's right edge with the FOB matrix's right edge.
                addFOBButton.Left = fobItem.Left+ fobItem.Width- addFOBButton.Width;
                addFOBButton.Top = fobLabel.Top;

                // Color Label
                SAPbouiCOM.Item colorLabel = oForm.Items.Item("STCOLOR");
                colorLabel.Left = colorLeft + 3;
                colorLabel.Top = areaTop + 14;




                // The second row begins below the first row, never inside it.
                int contentTop = matrixTop + rowHeight + 5;
                int gridTop = contentTop + 19;
                int saveTop = areaBottom - 35;
                int gridHeight = saveTop - gridTop - 8;

                oForm.Items.Item("STCONTNT").Left = fobLeft;
                oForm.Items.Item("STCONTNT").Top = contentTop;

                SAPbouiCOM.Item gridItem = oForm.Items.Item("GRDFAB");
                gridItem.Left = fobLeft;
                gridItem.Top = gridTop;
                gridItem.Width = tabArea.Width - 35;
                gridItem.Height = gridHeight;

                SAPbouiCOM.Item saveItem = oForm.Items.Item("BTNSAVE");
                saveItem.Left = areaLeft + 39;
                saveItem.Top = saveTop;

                // Load Fabrics button: bottom-right, aligned with Save button.
                SAPbouiCOM.Item loadFabricsItem = oForm.Items.Item("BTNLDFAB");
                loadFabricsItem.Left = areaRight - loadFabricsItem.Width - 28;
                loadFabricsItem.Top = saveTop;

                // Place footer items within the usable client area, below the tab.
                oForm.Items.Item("1").Top = footerTop;
                oForm.Items.Item("2").Top = footerTop;
                oForm.Items.Item("STREMRKS").Top = footerTop + 2;
                oForm.Items.Item("ETREMRKS").Top = footerTop;

                MTXFOB.AutoResizeColumns();
                MTXCOLOR.AutoResizeColumns();
                GRDFAB.AutoResizeColumns();

                // Summary Tab Resize
                SAPbouiCOM.Item summaryMatrix = oForm.Items.Item("MTXSUMRY");
                SAPbouiCOM.Item averageLabel = oForm.Items.Item("STAVGDTL");
                SAPbouiCOM.Item averageGrid = oForm.Items.Item("GRDAVGDT");

                int summaryLeft = areaLeft + 25;
                int summaryWidth = Math.Max(100, tabArea.Width - 54);
                int summaryTop = areaTop + 47;
                int summaryBottom = areaBottom - 17;
                int summaryAvailableHeight = Math.Max(100, summaryBottom - summaryTop);

                int summaryMatrixHeight = Math.Max(55, (int)Math.Round((summaryAvailableHeight - 50) * 0.65));
                int averageLabelTop = summaryTop + summaryMatrixHeight + 12;
                int averageGridTop = averageLabelTop + averageLabel.Height + 10;
                int averageGridHeight = Math.Max(20, summaryBottom - averageGridTop);

                summaryMatrix.Left = summaryLeft;
                summaryMatrix.Top = summaryTop;
                summaryMatrix.Width = summaryWidth;
                summaryMatrix.Height = summaryMatrixHeight;

                averageLabel.FromPane = 7;
                averageLabel.ToPane = 7;
                averageLabel.Left = summaryLeft + 3;
                averageLabel.Top = averageLabelTop;

                averageGrid.Left = summaryLeft;
                averageGrid.Top = averageGridTop;
                averageGrid.Width = summaryWidth;
                averageGrid.Height = averageGridHeight;
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText("Procurement Costing resize error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                if (frozen && oForm != null) oForm.Freeze(false);
            }
        }


    }
}
