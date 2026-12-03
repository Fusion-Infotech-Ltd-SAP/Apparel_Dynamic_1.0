using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Apparel_Dynamic_1._0.Helper;
using Apparel_Dynamic_1._0.Resources.Master;

namespace Apparel_Dynamic_1._0.Resources.Transaction
{
    [FormAttribute("Apparel_Dynamic_1._0.Resources.Transaction.CAD", "Resources/Transaction/CAD.b1f")]
    class CAD : UserFormBase
    {
        private static readonly Dictionary<string, string> _cadGridBaseline = new Dictionary<string, string>();
        private static readonly Dictionary<string, Tuple<string, int>> _cadDeleteContext = new Dictionary<string, Tuple<string, int>>();
        private static readonly Dictionary<string, string> _cadLoadedScope = new Dictionary<string, string>();

        private bool _isStatusReverting = false;
        private bool? _pendingAllColourState = null;
        private bool _isAllColourChanging = false;

        private readonly HashSet<string> _pendingConfirmationForms = new HashSet<string>();

        public CAD()
        {
        }

        private SAPbouiCOM.StaticText STSTATUS, STREMRKS, STMERSTS, STCADSTS, STSTYLCD, STSTYLDS, STMERCHN, STDOCNUM, STDOCDAT, STDRFTNO, STSLCLR, STCDCLR;
        private SAPbouiCOM.EditText ETSLCLR, ETREMRKS, ETSTYLCD, ETMERHN, ETSTYLDS, ETDOCNUM, ETMERCNM, ETDONTRY, ETDOCDAT, ETDRFTNO, ETCDCLR, ETDOCTRY, ETSTNTRY;
        private SAPbouiCOM.ComboBox CBSERIES, CBSTATUS;
        private SAPbouiCOM.Folder FOLMERCON, FOLCANCON, FOLTEMP;
        private SAPbouiCOM.Matrix MTXMRCON, MTXCDCLR, MTXCDCON;
        private SAPbouiCOM.Grid GRDCDCON, GRDSIZE, GRDSCLR;
        private SAPbouiCOM.LinkedButton LKSTYLNO, LKDRFTOR, LKMRCHND;
        private SAPbouiCOM.Button ADDButton, CancelButton, BTNFETCH, BTNLDCAD, BTNSAVE, BTNLDCLR, BTNRFRSH;
        private SAPbouiCOM.CheckBox CHKALCLR;



        public override void OnInitializeComponent()
        {
            //                               Static text
            this.STSTATUS = ((SAPbouiCOM.StaticText)(this.GetItem("STSTATUS").Specific));
            this.STSTYLCD = ((SAPbouiCOM.StaticText)(this.GetItem("STSTYLCD").Specific));
            this.STSTYLDS = ((SAPbouiCOM.StaticText)(this.GetItem("STSTYLDS").Specific));
            this.STMERCHN = ((SAPbouiCOM.StaticText)(this.GetItem("STMERHN").Specific));
            this.STDOCNUM = ((SAPbouiCOM.StaticText)(this.GetItem("STDOCNUM").Specific));
            this.STDOCDAT = ((SAPbouiCOM.StaticText)(this.GetItem("STDOCDAT").Specific));
            this.STDRFTNO = ((SAPbouiCOM.StaticText)(this.GetItem("STDRFTNO").Specific));
            this.STSLCLR = ((SAPbouiCOM.StaticText)(this.GetItem("STSLCLR").Specific));
            this.STCDCLR = ((SAPbouiCOM.StaticText)(this.GetItem("STCDCLR").Specific));
            //                               Edittext
            this.ETSLCLR = ((SAPbouiCOM.EditText)(this.GetItem("ETSLCLR").Specific));
            this.ETSTYLCD = ((SAPbouiCOM.EditText)(this.GetItem("ETSTYLCD").Specific));
            this.ETSTYLCD.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETSTYLCD_ChooseFromListAfter);
            this.ETSTYLDS = ((SAPbouiCOM.EditText)(this.GetItem("ETSTYLDS").Specific));
            this.ETDOCNUM = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCNUM").Specific));
            this.ETDOCDAT = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCDAT").Specific));
            this.ETDOCDAT.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.ETDOCDAT_LostFocusAfter);
            this.ETDRFTNO = ((SAPbouiCOM.EditText)(this.GetItem("ETDRFTNO").Specific));
            this.ETDRFTNO.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETDRFTNO_ChooseFromListAfter);
            this.ETDRFTNO.ChooseFromListBefore += new SAPbouiCOM._IEditTextEvents_ChooseFromListBeforeEventHandler(this.ETDRFTNO_ChooseFromListBefore);
            this.ETCDCLR = ((SAPbouiCOM.EditText)(this.GetItem("ETCDCLR").Specific));
            this.ETDOCTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCTRY").Specific));
            //                               Combo box
            this.CBSERIES = ((SAPbouiCOM.ComboBox)(this.GetItem("CBSERIES").Specific));
            this.CBSERIES.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.CBSERIES_ComboSelectAfter);
            this.CBSTATUS = ((SAPbouiCOM.ComboBox)(this.GetItem("CBSTATUS").Specific));
            this.CBSTATUS.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.CBSTATUS_ComboSelectAfter);
            //                               Folder
            //         this.FOLMERCON = ((SAPbouiCOM.Folder)(this.GetItem("FOLMERCON").Specific));
            //         this.FOLCANCON = ((SAPbouiCOM.Folder)(this.GetItem("FOLCANCN").Specific));
            this.FOLMERCON = ((SAPbouiCOM.Folder)(this.GetItem("FOLMERCON").Specific));
            this.FOLMERCON.ClickAfter += new SAPbouiCOM._IFolderEvents_ClickAfterEventHandler(this.CADFolder_ClickAfter);
            this.FOLCANCON = ((SAPbouiCOM.Folder)(this.GetItem("FOLCANCN").Specific));
            this.FOLCANCON.ClickAfter += new SAPbouiCOM._IFolderEvents_ClickAfterEventHandler(this.CADFolder_ClickAfter);
            this.FOLTEMP = ((SAPbouiCOM.Folder)(this.GetItem("FOLTEMP").Specific));
            //                               Matrix
            this.MTXMRCON = ((SAPbouiCOM.Matrix)(this.GetItem("MTXMRCON").Specific));
            this.MTXMRCON.LostFocusAfter += new SAPbouiCOM._IMatrixEvents_LostFocusAfterEventHandler(this.MTXMRCON_LostFocusAfter);
            this.MTXMRCON.ChooseFromListAfter += new SAPbouiCOM._IMatrixEvents_ChooseFromListAfterEventHandler(this.MTXMRCON_ChooseFromListAfter);
            this.MTXMRCON.ChooseFromListBefore += new SAPbouiCOM._IMatrixEvents_ChooseFromListBeforeEventHandler(this.MTXMRCON_ChooseFromListBefore);
            this.MTXCDCLR = ((SAPbouiCOM.Matrix)(this.GetItem("MTXCDCLR").Specific));
            this.MTXCDCLR.ClickAfter += new SAPbouiCOM._IMatrixEvents_ClickAfterEventHandler(this.MTXCDCLR_ClickAfter);
            this.MTXCDCLR.DoubleClickAfter += new SAPbouiCOM._IMatrixEvents_DoubleClickAfterEventHandler(this.MTXCDCLR_DoubleClickAfter);
            this.MTXCDCON = ((SAPbouiCOM.Matrix)(this.GetItem("MTXCDCON").Specific));
            //                               Grid
            this.GRDCDCON = ((SAPbouiCOM.Grid)(this.GetItem("GRDCDCON").Specific));
            this.GRDCDCON.ValidateAfter += new SAPbouiCOM._IGridEvents_ValidateAfterEventHandler(this.GRDCDCON_ValidateAfter);
            //   this.GRDCDCON.ChooseFromListBefore += new SAPbouiCOM._IGridEvents_ChooseFromListBeforeEventHandler(this.GRDCDCON_ChooseFromListBefore);
            //   this.GRDCDCON.ChooseFromListAfter += new SAPbouiCOM._IGridEvents_ChooseFromListAfterEventHandler(this.GRDCDCON_ChooseFromListAfter);
            this.GRDSIZE = ((SAPbouiCOM.Grid)(this.GetItem("GRDSIZE").Specific));
            //                               Button
            this.ADDButton = ((SAPbouiCOM.Button)(this.GetItem("1").Specific));
            this.ADDButton.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.ADDButton_PressedAfter);
            //this.ADDButton.PressedBefore += new SAPbouiCOM._IButtonEvents_PressedBeforeEventHandler(this.ADDButton_PressedBefore);
            this.CancelButton = ((SAPbouiCOM.Button)(this.GetItem("2").Specific));
            this.BTNFETCH = ((SAPbouiCOM.Button)(this.GetItem("BTNFETCH").Specific));
            this.BTNFETCH.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNFETCH_PressedAfter);
            this.BTNLDCAD = ((SAPbouiCOM.Button)(this.GetItem("BTNLDCAD").Specific));
            this.BTNLDCAD.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNLDCAD_PressedAfter);
            this.BTNSAVE = ((SAPbouiCOM.Button)(this.GetItem("BTNSAVE").Specific));
            this.BTNSAVE.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNSAVE_PressedAfter);
            this.GRDSCLR = ((SAPbouiCOM.Grid)(this.GetItem("GRDSCLR").Specific));
            this.GRDSCLR.DoubleClickAfter += new SAPbouiCOM._IGridEvents_DoubleClickAfterEventHandler(this.GRDSCLR_DoubleClickAfter);
            this.ETSTNTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETSTNTRY").Specific));
            this.ETMERCNM = ((SAPbouiCOM.EditText)(this.GetItem("ETMERCNM").Specific));
            this.ETDONTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETDONTRY").Specific));
            this.ETMERHN = ((SAPbouiCOM.EditText)(this.GetItem("ETMERHN").Specific));
            this.ETMERHN.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETMERHN_ChooseFromListAfter);
            this.LKSTYLNO = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKSTYLNO").Specific));
            this.LKSTYLNO.PressedAfter += new SAPbouiCOM._ILinkedButtonEvents_PressedAfterEventHandler(this.LKSTYLNO_PressedAfter);
            this.LKDRFTOR = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKDRFTOR").Specific));
            this.LKMRCHND = ((SAPbouiCOM.LinkedButton)(this.GetItem("LKMRCHND").Specific));
            this.BTNLDCLR = ((SAPbouiCOM.Button)(this.GetItem("BTNLDCLR").Specific));
            this.BTNLDCLR.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTNLDCLR_PressedAfter);
            this.STREMRKS = ((SAPbouiCOM.StaticText)(this.GetItem("STREMRKS").Specific));
            this.ETREMRKS = ((SAPbouiCOM.EditText)(this.GetItem("ETREMRKS").Specific));
            this.CHKALCLR = ((SAPbouiCOM.CheckBox)(this.GetItem("CHKALCLR").Specific));
            this.CHKALCLR.ClickBefore += new SAPbouiCOM._ICheckBoxEvents_ClickBeforeEventHandler(this.CHKALCLR_ClickBefore);
            this.CHKALCLR.ClickAfter += new SAPbouiCOM._ICheckBoxEvents_ClickAfterEventHandler(this.CHKALCLR_ClickAfter);
            this.BTNRFRSH = ((SAPbouiCOM.Button)(this.GetItem("BTNRFRSH").Specific));
            this.STMERSTS = ((SAPbouiCOM.StaticText)(this.GetItem("STMERSTS").Specific));
            this.STCADSTS = ((SAPbouiCOM.StaticText)(this.GetItem("STCADSTS").Specific));
            this.OnCustomInitialize();

        }

        public override void OnInitializeFormEvents()
        {
            this.ResizeAfter += new SAPbouiCOM.Framework.FormBase.ResizeAfterHandler(this.Form_ResizeAfter);
            this.DataLoadAfter += new SAPbouiCOM.Framework.FormBase.DataLoadAfterHandler(this.Form_DataLoadAfter);
            this.RightClickBefore += new SAPbouiCOM.Framework.FormBase.RightClickBeforeHandler(this.Form_RightClickBefore);
            this.DataUpdateAfter += new DataUpdateAfterHandler(this.Form_DataUpdateAfter);

            this.DataAddBefore += new DataAddBeforeHandler(this.Form_DataAddBefore);
            this.DataUpdateBefore += new DataUpdateBeforeHandler(this.Form_DataUpdateBefore);
        }


        private void OnCustomInitialize()
        {
            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE)
            {
                ((SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific).Checked = false;
            }

            oForm.Items.Item("BTNLDCAD").Enabled = false;
            oForm.Items.Item("BTNSAVE").Enabled = false;
            oForm.Items.Item("BTNRFRSH").Enabled = false;

            DisableAllGridColumns((SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific);
        }

        //__________________________________________Form_Basic______________________________________________

        //private void Form_DataLoadAfter(ref SAPbouiCOM.BusinessObjectInfo pVal)
        //{
        //    LoadHeaderColourSizeInfo(pVal.FormUID);
        //    LoadCADConsumptionDetails(pVal.FormUID);
        //    SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
        //    Global.GFunc.SetItemsEnabled(oForm, false, "ETDOCNUM", "CBSERIES", "ETDOCDAT", "ETMERCNM", "ETSTYLDS", "ETSTYLCD", "ETDRFTNO");
        //    Global.GFunc.AddLineIfLastRowHasValue(oForm, "MTXMRCON", "@FIL_DR_CADMFAB", "U_ITEMCODE");

        //}

        private void Form_DataAddBefore(ref SAPbouiCOM.BusinessObjectInfo pVal, out bool BubbleEvent)
        {
            ValidateCADBeforePersistence(pVal.FormUID, out BubbleEvent);
        }

        private void Form_DataUpdateBefore(ref SAPbouiCOM.BusinessObjectInfo pVal, out bool BubbleEvent)
        {
            ValidateCADBeforePersistence(pVal.FormUID, out BubbleEvent);
        }

        private void ValidateCADBeforePersistence(string formUID, out bool BubbleEvent)
        {
            BubbleEvent = false;
            SAPbouiCOM.Form oForm = null;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(formUID);

                bool isValid = false;

                ValidateForm(ref oForm, ref isValid);

                BubbleEvent = isValid;

                if (!BubbleEvent && _pendingConfirmationForms.Remove(formUID))
                    RestoreCADStatusToDraft(oForm);
            }
            catch (Exception ex)
            {
                BubbleEvent = false;

                if (oForm != null && _pendingConfirmationForms.Remove(formUID))
                    RestoreCADStatusToDraft(oForm);

                Global.GFunc.ShowError($"CAD Document Validation Error: {ex.Message}");
            }
        }

        private void Form_DataLoadAfter(ref SAPbouiCOM.BusinessObjectInfo pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                if (!pVal.ActionSuccess)
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                oForm.Freeze(true);
                frozen = true;

                SAPbouiCOM.DBDataSource headerDB =oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                string status = headerDB.GetValue("U_STATUS", 0).Trim();

                // Reset previous document's View Mode before loading details.
                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE)
                {
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_OK_MODE;
                }

                // Load existing document details.
                LoadHeaderColourSizeInfo(pVal.FormUID);
                LoadCADConsumptionDetails(pVal.FormUID);

                // Preserve existing header restrictions.
                Global.GFunc.SetItemsEnabled(oForm, false, "ETDOCNUM", "CBSERIES", "ETDOCDAT", "ETMERHN", "ETMERCNM", "ETSTYLDS", "ETSTYLCD", "ETDRFTNO");

                // Clear previous document's delete context.
                _cadDeleteContext.Remove(oForm.UniqueID);
                oForm.EnableMenu("1293", false);

                if (status == "C")
                {
                    // Confirmed document.
                    ApplyCADViewMode(oForm);
                }
                else if (status == "D")
                {
                    // Draft document.
                    ApplyCADDraftMode(oForm);

                    // Initialize missing historical references.
                    if (InitializeHistoricalCADReferences(oForm))
                        LoadCADConsumptionDetails(pVal.FormUID);

                    Global.GFunc.AddLineIfLastRowHasValue(oForm, "MTXMRCON", "@FIL_DR_CADMFAB", "U_ITEMCODE");
                }
                else
                {
                    // Do not treat an unexpected status as an editable Draft.
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_VIEW_MODE;

                    Global.GFunc.ShowError("Invalid CAD document status.");
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Data Load Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        private void Form_RightClickBefore(ref SAPbouiCOM.ContextMenuInfo eventInfo, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(eventInfo.FormUID);
                if (eventInfo.ItemUID == "MTXMRCON" || eventInfo.ItemUID == "GRDCDCON")
                {
                    _cadDeleteContext[oForm.UniqueID] = Tuple.Create(eventInfo.ItemUID, eventInfo.Row);
                    oForm.EnableMenu("1293", true);
                }
                else
                {
                    _cadDeleteContext.Remove(oForm.UniqueID);
                    oForm.EnableMenu("1293", false);
                }
            }
            catch (Exception ex) { Global.GFunc.ShowError($"CAD right click error: {ex.Message}"); }
        }

        //private void Form_DataUpdateAfter(ref SAPbouiCOM.BusinessObjectInfo pVal)
        //{
        //    LoadCADConsumptionDetails(pVal.FormUID);

        //}

        private void Form_DataUpdateAfter(ref SAPbouiCOM.BusinessObjectInfo pVal)
        {
            try
            {
                SAPbouiCOM.Form oForm =
                    Application.SBO_Application.Forms.Item(pVal.FormUID);

                bool isPendingConfirmation =
                    _pendingConfirmationForms.Remove(oForm.UniqueID);

                if (!pVal.ActionSuccess)
                {
                    if (isPendingConfirmation)
                        RestoreCADStatusToDraft(oForm);

                    return;
                }

                LoadCADConsumptionDetails(pVal.FormUID);

                SAPbouiCOM.DBDataSource headerDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                string status = headerDB.GetValue("U_STATUS", 0).Trim();

                if (status == "C")
                {
                    ApplyCADViewMode(oForm);
                }
                else if (status == "D")
                {
                    UpdateCADLoadButtonState(oForm);
                    oForm.Items.Item("BTNSAVE").Enabled = false;
                    oForm.Items.Item("BTNRFRSH").Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Data Update Error: {ex.Message}");
            }
        }

        //__________________________________________Linked Button______________________________________________
        private void LKSTYLNO_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            SAPbouiCOM.EditText ETSMPLCD = (SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLCD").Specific;
            string sampleCode = ETSMPLCD.Value.Trim();
            StyleMaster style = new StyleMaster();
            style.Show();
            //styleMaster. = Global.G_UI_Application.Forms.ActiveForm;
            SAPbouiCOM.Form cForm = Application.SBO_Application.Forms.Item("FIL_FRM_STYLMSTR");
            try
            {
                cForm.Freeze(true);
                cForm.Mode = SAPbouiCOM.BoFormMode.fm_FIND_MODE;
                cForm.Items.Item("ETSLCODE").Enabled = true;
                SAPbouiCOM.EditText cETSLCODE = (SAPbouiCOM.EditText)cForm.Items.Item("ETSLCODE").Specific;
                cETSLCODE.Value = sampleCode;
                cForm.Items.Item("1").Click();
                cForm.Items.Item("FOLSIZE").Click();
                cForm.Freeze(false);
            }
            catch (Exception ex)
            {
                cForm.Freeze(false);
            }

        }


        //__________________________________________ Button_______________________________________
        private void BTNSAVE_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;

                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D" || oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE || oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                if (!_cadLoadedScope.TryGetValue(oForm.UniqueID, out string activeScope))
                    throw new InvalidOperationException("Please load CAD consumption before saving.");

                string selectedColour = ((SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific).Value.Trim();
                bool isBulk = IsAllCADColour(activeScope);

                if (!string.Equals(activeScope, selectedColour, StringComparison.OrdinalIgnoreCase) || chk.Checked != isBulk)
                    throw new InvalidOperationException("Selected colour does not match the loaded CAD scope.");

                SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;
                SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;

                merch.FlushToDataSource();
                stored.FlushToDataSource();

                var groups = ReadCADColours(colours);

                if (!isBulk && !groups.Contains(activeScope, StringComparer.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Selected CAD colour is no longer available.");

                var gridRows = ReadCADGrid(oForm);
                var existing = ReadStoredCAD(oForm);

                ValidateCADRowsForSave(oForm, gridRows, activeScope);
                ValidateStoredCADRecords(existing);

                List<Dictionary<string, string>> finalRecords;

                if (isBulk)
                {
                    finalRecords = BuildBulkCADRecords(oForm, gridRows);

                    if (existing.Count > 0)
                    {
                        int answer = Application.SBO_Application.MessageBox("Existing CAD consumption records are available.\n\nSaving ALLColour consumption will replace existing colour-wise consumption values.\n\nAre you sure you want to continue?", 2, "OK", "Cancel");

                        if (answer != 1)
                            return;
                    }
                }
                else
                {
                    finalRecords = BuildIndividualCADRecords(existing, gridRows, activeScope);
                }

                // Validate all records before modifying the stored CAD matrix.
                ValidateStoredCADRecords(finalRecords);

                oForm.Freeze(true);
                frozen = true;

                try
                {
                    WriteStoredCAD(oForm, finalRecords);
                }
                catch
                {
                    // Attempt to restore previous records if writing fails.
                    WriteStoredCAD(oForm, existing);
                    throw;
                }

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                FillCADGrid(oForm, gridRows, false);
                RememberCADGrid(oForm);

                _cadLoadedScope[oForm.UniqueID] = activeScope;

                SetCADConsumptionGridEditableForColour(oForm);
                oForm.Items.Item("BTNSAVE").Enabled = true;

                Application.SBO_Application.StatusBar.SetText($"CAD consumption saved successfully. Total stored records: {finalRecords.Count}. Click SAP Add/Update to persist changes.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Save Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        private void BTNLDCAD_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;

                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D" || oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE || oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                if (!chk.Checked)
                {
                    Global.GFunc.ShowError("Please check Applicable For ALL Colour first.");
                    return;
                }

                if (!CheckCADGridSaved(oForm))
                    return;

                oForm.Freeze(true);
                frozen = true;

                ResetCADLoadedScope(oForm);
                DisableAllGridColumns((SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific);

                LoadAllColourCAD(oForm);

                ((SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific).Value = "ALLColour";

                _cadLoadedScope[oForm.UniqueID] = "ALLColour";

                SetCADConsumptionGridEditableForColour(oForm);
                oForm.Items.Item("BTNSAVE").Enabled = true;

                Application.SBO_Application.StatusBar.SetText("ALLColour CAD consumption loaded successfully.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Load CAD Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        private void ADDButton_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            //Series Initialization
            SAPbouiCOM.DBDataSource oDBH = (SAPbouiCOM.DBDataSource)oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");   //DEFINE  DATASOURCES.
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE)
            {
                SAPbouiCOM.ComboBox ocmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("CBSERIES").Specific;
                Global.GFunc.LoadComboBoxSeries(ocmb, "FIL_D_CADFABCN");  //Object Type
                string ocmbvalue = ocmb.Selected.Value;
                long docno = oForm.BusinessObject.GetNextSerialNumber(ocmbvalue, "FIL_D_CADFABCN");

                oDBH.SetValue("DocNum", 0, docno.ToString()); // only set the value in string.

                //Date
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETDOCDAT").Specific).Value = DateTime.Now.ToString("yyyyMMdd");
            }


        }

        private void ADDButton_PressedBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {

            BubbleEvent = true;
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE || oForm.Mode == SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
            {
                ValidateForm(ref oForm, ref BubbleEvent);
            }

        }

        private void BTNFETCH_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                string docEntry = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDONTRY").Specific).Value.Trim();
                if (string.IsNullOrWhiteSpace(docEntry)) { Global.GFunc.ShowError("Please select Draft Order first."); return; }
                oForm.Freeze(true);
                string query = $@"SELECT DISTINCT T0.""U_FGCOLOUR"" AS ""Colour Code"", T0.""U_FGCOLRNM"" AS ""Colour Name"", T0.""U_FGSIZE"" AS ""Size Code"", T1.""Name"" AS ""Size Name"" FROM ""QUT1"" T0 LEFT JOIN ""@FIL_MH_SIZEMSTR"" T1 ON T0.""U_FGSIZE"" = T1.""Code"" WHERE T0.""DocEntry"" = '{docEntry.Replace("'", "''")}' AND IFNULL(T0.""U_FGCOLOUR"", '') <> '' AND IFNULL(T0.""U_FGSIZE"", '') <> '' ORDER BY T0.""U_FGCOLOUR"", T0.""U_FGSIZE""";
                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                rs.DoQuery(query);
                if (rs.EoF) { Global.GFunc.ShowError("No Colour and Size data found for the selected Draft Order."); return; }
                SAPbouiCOM.DataTable dtClr = oForm.DataSources.DataTables.Item("DT_CLR");
                SAPbouiCOM.DataTable dtSize = oForm.DataSources.DataTables.Item("DT_SIZE");
                dtClr.Rows.Clear(); dtSize.Rows.Clear();
                var colourSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var sizeSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                while (!rs.EoF)
                {
                    string colourCode = rs.Fields.Item("Colour Code").Value.ToString().Trim();
                    string colourName = rs.Fields.Item("Colour Name").Value.ToString().Trim();
                    string sizeCode = rs.Fields.Item("Size Code").Value.ToString().Trim();
                    string sizeName = rs.Fields.Item("Size Name").Value.ToString().Trim();
                    if (colourSet.Add(colourCode)) { dtClr.Rows.Add(); int row = dtClr.Rows.Count - 1; dtClr.SetValue("Colour Code", row, colourCode); dtClr.SetValue("Colour Name", row, colourName); }
                    if (!string.IsNullOrWhiteSpace(sizeCode) && sizeSet.Add(sizeCode)) { dtSize.Rows.Add(); int row = dtSize.Rows.Count - 1; dtSize.SetValue("Size Code", row, sizeCode); dtSize.SetValue("Size Name", row, sizeName); dtSize.SetValue("Quantity", row, 0); }
                    rs.MoveNext();
                }
                ((SAPbouiCOM.Grid)oForm.Items.Item("GRDSCLR").Specific).AutoResizeColumns();
                ((SAPbouiCOM.Grid)oForm.Items.Item("GRDSIZE").Specific).AutoResizeColumns();
                Application.SBO_Application.StatusBar.SetText("Colour and Size fetched. Click Load Colour to populate CAD colours.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex) { Global.GFunc.ShowError($"Fetch failed: {ex.Message}"); }
            finally { if (oForm != null) oForm.Freeze(false); }
        }

        private void BTNLDCLR_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form form = null;
            bool frozen = false;

            try
            {
                form = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.DBDataSource headerDB = form.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                // Allow changes only in editable Draft documents.
                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D" ||
                    form.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE ||
                    form.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                if (!CheckCADGridSaved(form))
                    return;

                SAPbouiCOM.DataTable dtClr = form.DataSources.DataTables.Item("DT_CLR");
                SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)form.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)form.Items.Item("MTXCDCLR").Specific;

                var codes = new List<Tuple<string, string>>();
                var uniqueColours = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                bool hasMerch = false;
                bool hasUnchecked = false;

                // Check Merchandise materials and colour applicability.
                for (int i = 1; i <= merch.RowCount; i++)
                {
                    if (string.IsNullOrWhiteSpace(MatrixText(merch, "CLITMCOD", i)))
                        continue;

                    hasMerch = true;

                    if (!IsMerchChecked(merch, i))
                        hasUnchecked = true;
                }

                if (!hasMerch)
                {
                    Global.GFunc.ShowError("Please enter Merchandise Consumption items first.");
                    return;
                }

                // Fetch individual colours from Draft Order.
                for (int i = 0; i < dtClr.Rows.Count; i++)
                {
                    string code = dtClr.GetValue("Colour Code", i).ToString().Trim();
                    string name = dtClr.GetValue("Colour Name", i).ToString().Trim();

                    if (string.IsNullOrWhiteSpace(code) || IsAllCADColour(code) || IsNoCADColour(code))
                        continue;

                    if (uniqueColours.Add(code))
                        codes.Add(Tuple.Create(code, name));
                }

                if (codes.Count == 0)
                {
                    Global.GFunc.ShowError("Please click FETCH to load the available colours first.");
                    return;
                }

                // Add NoColour only when non-colour-applicable materials exist.
                if (hasUnchecked)
                    codes.Add(Tuple.Create("NoColour", "NoColour"));

                form.Freeze(true);
                frozen = true;

                // Update CAD Colour matrix only.
                SAPbouiCOM.DBDataSource db = form.DataSources.DBDataSources.Item("@FIL_DR_CADFABCL");

                db.Clear();

                for (int i = 0; i < codes.Count; i++)
                {
                    db.InsertRecord(i);
                    db.SetValue("LineId", i, (i + 1).ToString());
                    db.SetValue("U_COLORCODE", i, codes[i].Item1);
                    db.SetValue("U_COLORNAME", i, codes[i].Item2);
                }

                colours.LoadFromDataSource();
                colours.AutoResizeColumns();

                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)form.Items.Item("CHKALCLR").Specific;

                ((SAPbouiCOM.EditText)form.Items.Item("ETCDCLR").Specific).Value = chk.Checked ? "ALLColour" : "";

                DisableAllGridColumns((SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific);

                ResetCADLoadedScope(form);
                UpdateCADLoadButtonState(form);


               // DisableAllGridColumns((SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific);

                if (form.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    form.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                Application.SBO_Application.StatusBar.SetText("CAD colours loaded successfully.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Load Colour Error: {ex.Message}");
            }
            finally
            {
                if (frozen && form != null)
                    form.Freeze(false);
            }
        }

        //___________________________________________Check Boxx _________________________________________________________
        private void CHKALCLR_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                if (_isAllColourChanging || !_pendingAllColourState.HasValue)
                    return;

                bool requestedState = _pendingAllColourState.Value;
                _pendingAllColourState = null;
                _isAllColourChanging = true;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;
                SAPbouiCOM.EditText selectedColour = (SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific;

                oForm.Freeze(true);
                frozen = true;

                ClearCADWorkingGrid(oForm);

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                headerDB.SetValue("U_CHKALLCLR", 0, requestedState ? "Y" : "N");

                if (chk.Checked != requestedState)
                    chk.Checked = requestedState;

                selectedColour.Value = requestedState ? "ALLColour" : "";

                UpdateCADLoadButtonState(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"ALLColour Selection Error: {ex.Message}");
            }
            finally
            {
                _pendingAllColourState = null;
                _isAllColourChanging = false;

                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        private void CHKALCLR_ClickBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (_isAllColourChanging)
                    return;

                _pendingAllColourState = null;

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;

                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D" || oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE || oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                {
                    BubbleEvent = false;
                    return;
                }

                if (!CheckCADGridSaved(oForm))
                {
                    BubbleEvent = false;
                    return;
                }

                bool requestedState = !chk.Checked;

                if (requestedState)
                {
                    SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;
                    stored.FlushToDataSource();

                    if (ReadStoredCAD(oForm).Count > 0)
                    {
                        int answer = Application.SBO_Application.MessageBox("Existing CAD consumption records are available.\n\nSwitching to ALLColour mode and saving new consumption may overwrite existing colour-wise values.\n\nAre you sure you want to continue?", 2, "OK", "Cancel");

                        if (answer != 1)
                        {
                            BubbleEvent = false;
                            return;
                        }
                    }
                }

                _pendingAllColourState = requestedState;
            }
            catch (Exception ex)
            {
                _pendingAllColourState = null;
                BubbleEvent = false;
                Global.GFunc.ShowError($"ALLColour Validation Error: {ex.Message}");
            }
        }


        //__________________________________________Combobox_______________________________________
        private void CBSERIES_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (oForm.Mode != SAPbouiCOM.BoFormMode.fm_ADD_MODE)
                    return;

                SAPbouiCOM.ComboBox cbSeries = (SAPbouiCOM.ComboBox)oForm.Items.Item("CBSERIES").Specific;
                SAPbouiCOM.EditText etDocNum = (SAPbouiCOM.EditText)oForm.Items.Item("ETDOCNUM").Specific;

                if (cbSeries.Selected == null ||
                    string.IsNullOrWhiteSpace(cbSeries.Selected.Value))
                    return;

                string seriesValue = cbSeries.Selected.Value.Trim();
                long docNo = oForm.BusinessObject.GetNextSerialNumber(seriesValue, "FIL_D_CADFABCN");

                if (docNo <= 0)
                {
                    Global.GFunc.ShowError("Next document number not found for selected series.");
                    etDocNum.Value = "";
                    return;
                }
                etDocNum.Value = docNo.ToString();
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError("Series change error: " + ex.Message);
            }

        }


        private void CBSTATUS_ComboSelectAfter(object sboObject,SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;

            try
            {
                if (_isStatusReverting)
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.ComboBox statusCombo =
                    (SAPbouiCOM.ComboBox)oForm.Items.Item("CBSTATUS").Specific;

                if (statusCombo.Selected == null)
                    return;

                string selectedStatus = statusCombo.Selected.Value.Trim();

                if (selectedStatus != "C")
                    return;

                // Confirm an existing saved document only.
                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE)
                {
                    Application.SBO_Application.MessageBox(
                        "Please save the CAD document as Draft before confirming.",
                        1,
                        "OK");

                    RestoreCADStatusToDraft(oForm);
                    return;
                }

                if (oForm.Mode != SAPbouiCOM.BoFormMode.fm_UPDATE_MODE &&
                    oForm.Mode != SAPbouiCOM.BoFormMode.fm_OK_MODE)
                {
                    RestoreCADStatusToDraft(oForm);
                    return;
                }

                // Check unsaved CAD grid changes.
                if (!CheckCADGridSaved(oForm))
                {
                    RestoreCADStatusToDraft(oForm);
                    return;
                }

                // Validate both consumption matrices.
                if (!ValidateCADConfirmation(oForm))
                {
                    RestoreCADStatusToDraft(oForm);
                    return;
                }

                // Existing colour-consistency validation.
                if (!ValidateCADColourConsistency(oForm))
                {
                    RestoreCADStatusToDraft(oForm);
                    return;
                }

                int answer = Application.SBO_Application.MessageBox(
                    "Are you sure you want to confirm this CAD document?\n\n" +
                    "After confirmation, the document will become read-only " +
                    "and no further changes will be allowed.",
                    1,
                    "OK",
                    "Cancel");

                if (answer != 1)
                {
                    RestoreCADStatusToDraft(oForm);
                    return;
                }

                // Register confirmation before triggering SAP Update.
                _pendingConfirmationForms.Add(oForm.UniqueID);

                SAPbouiCOM.DBDataSource headerDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                headerDB.SetValue("U_STATUS", 0, "C");

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                // Save confirmation using the existing SAP Update workflow.
                oForm.Items.Item("1").Click();
            }
            catch (Exception ex)
            {
                if (oForm != null)
                    _pendingConfirmationForms.Remove(oForm.UniqueID);

                Global.GFunc.ShowError(
                    $"CAD Confirmation Error: {ex.Message}");
            }
        }
        //__________________________________________Lost Focus___________________________________________
        private void ETDOCDAT_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                if (oForm.Mode != SAPbouiCOM.BoFormMode.fm_ADD_MODE)
                    return;

                string docDate = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDOCDAT").Specific).Value.Trim();

                if (string.IsNullOrWhiteSpace(docDate))
                    return;

                SAPbouiCOM.DBDataSource oDBH = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                Global.GFunc.UpdateSeriesAndDocNumByDate(oForm, oDBH, docDate, "FIL_D_CADFABCN");

            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError("Doc Date Series Error: " + ex.Message);
            }

        }

        private void MTXMRCON_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (pVal.Row <= 0)
                    return;

                if (pVal.ColUID != "CLCTWDIN" &&
                    pVal.ColUID != "CLCTWDCM")
                    return;

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.EditText txtInch = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLCTWDIN").Cells.Item(pVal.Row).Specific;
                SAPbouiCOM.EditText txtCM = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLCTWDCM").Cells.Item(pVal.Row).Specific;

                // Inch → CM
                if (pVal.ColUID == "CLCTWDIN")
                {
                    double inch;

                    if (double.TryParse(txtInch.Value.Trim(), out inch))
                    {
                        if (inch < 0)
                        {
                            txtInch.Value = "0";
                            txtCM.Value = "0";
                            return;
                        }

                        txtCM.Value = (inch * 2.54).ToString("0.##");
                    }
                    else
                    {
                        txtCM.Value = "";
                    }
                }

                // CM → Inch
                else if (pVal.ColUID == "CLCTWDCM")
                {
                    double cm;

                    if (double.TryParse(txtCM.Value.Trim(), out cm))
                    {
                        if (cm < 0)
                        {
                            txtCM.Value = "0";
                            txtInch.Value = "0";
                            return;
                        }

                        txtInch.Value = (cm / 2.54).ToString("0.##");
                    }
                    else
                    {
                        txtInch.Value = "";
                    }
                }
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    "Width conversion error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
                );
            }
        }

        //___________________________________________CFL__________________________________________________
       
        //private void GRDCDCON_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        //{
        //    BubbleEvent = true;

        //    try
        //    {
        //        SAPbouiCOM.Form oForm =
        //            Application.SBO_Application.Forms.Item(pVal.FormUID);

        //        string cflUID = "";

        //        if (pVal.ColUID == "UseType")
        //        {
        //            cflUID = "CFL_USE2";
        //        }
        //        else if (pVal.ColUID == "Position")
        //        {
        //            cflUID = "CFL_POS2";
        //        }
        //        else if (pVal.ColUID == "ItemCode")
        //        {
        //            cflUID = "CFL_ITM2";
        //        }
        //        else
        //        {
        //            return;
        //        }

        //        SAPbouiCOM.ChooseFromList oCFL =
        //            oForm.ChooseFromLists.Item(cflUID);

        //        SAPbouiCOM.Conditions oCons =
        //            new SAPbouiCOM.Conditions();

        //        SAPbouiCOM.Condition oCon1 = oCons.Add();

        //        if (pVal.ColUID == "ItemCode")
        //        {
        //            oCon1.Alias = "InvntItem";
        //            oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
        //            oCon1.CondVal = "Y";
        //        }
        //        else
        //        {
        //            oCon1.Alias = "U_ACTIVE";
        //            oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
        //            oCon1.CondVal = "Y";
        //        }

        //        oCFL.SetConditions(oCons);
        //    }
        //    catch (Exception ex)
        //    {
        //        Application.SBO_Application.StatusBar.SetText(
        //            "Grid CFL condition error: " + ex.Message,
        //            SAPbouiCOM.BoMessageTime.bmt_Short,
        //            SAPbouiCOM.BoStatusBarMessageType.smt_Error
        //        );

        //        BubbleEvent = false;
        //    }
        //}

        //private void GRDCDCON_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        //{
        //    try
        //    {
        //        SAPbouiCOM.ISBOChooseFromListEventArg cflArg =
        //            (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

        //        SAPbouiCOM.DataTable selectedDt = cflArg.SelectedObjects;

        //        if (selectedDt == null || selectedDt.Rows.Count == 0)
        //            return;

        //        SAPbouiCOM.Form oForm =
        //            Application.SBO_Application.Forms.Item(pVal.FormUID);

        //        SAPbouiCOM.Grid oGrid =
        //            (SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;

        //        SAPbouiCOM.DataTable dtCAD =
        //            oForm.DataSources.DataTables.Item("DT_CADCN");

        //        int dtRow = oGrid.GetDataTableRowIndex(pVal.Row);

        //        if (dtRow < 0)
        //            return;

        //        if (pVal.ColUID == "UseType")
        //        {
        //            string code = selectedDt.GetValue("Code", 0).ToString().Trim();
        //            string name = selectedDt.GetValue("Name", 0).ToString().Trim();
        //            dtCAD.SetValue("UseType", dtRow, code);
        //            dtCAD.SetValue("UseType Desc", dtRow, name);
        //        }
        //        else if (pVal.ColUID == "Position")
        //        {
        //            string code = selectedDt.GetValue("Code", 0).ToString().Trim();
        //            dtCAD.SetValue("Position", dtRow, code);
        //        }
        //        else if (pVal.ColUID == "ItemCode")
        //        {
        //            string itemCode = selectedDt.GetValue("ItemCode", 0).ToString().Trim();
        //            string itemName = selectedDt.GetValue("ItemName", 0).ToString().Trim();
        //            string inventoryUom = selectedDt.GetValue("InvntryUom", 0).ToString().Trim();

        //            dtCAD.SetValue("ItemCode", dtRow, itemCode);
        //            dtCAD.SetValue("Item Desc", dtRow, itemName);
        //            dtCAD.SetValue("UoM", dtRow, inventoryUom);

        //            // Add new row only if current row is last row
        //            if (dtRow == dtCAD.Rows.Count - 1)
        //            {
        //                dtCAD.Rows.Add(1);

        //                int newRow = dtCAD.Rows.Count - 1;

        //                dtCAD.SetValue("UseType", newRow, "");
        //                dtCAD.SetValue("UseType Desc", newRow, "");
        //                dtCAD.SetValue("Position", newRow, "");
        //                dtCAD.SetValue("ItemCode", newRow, "");
        //                dtCAD.SetValue("Item Desc", newRow, "");
        //                dtCAD.SetValue("UoM", newRow, "");
        //                dtCAD.SetValue("Consumption", newRow, 0);
        //                dtCAD.SetValue("Shrinkage", newRow, 0);
        //                dtCAD.SetValue("Wastage", newRow, 0);
        //                dtCAD.SetValue("Cut WD Inch", newRow, 0);
        //                dtCAD.SetValue("Cut WD CM", newRow, 0);
        //                dtCAD.SetValue("Total Consumption", newRow, 0);
        //                dtCAD.SetValue("Remarks", newRow, "");

        //                // Keep same colour
        //                dtCAD.SetValue("BSCLR", newRow, dtCAD.GetValue("BSCLR", dtRow).ToString());
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Application.SBO_Application.StatusBar.SetText(
        //            "Grid CFL After error: " + ex.Message,
        //            SAPbouiCOM.BoMessageTime.bmt_Short,
        //            SAPbouiCOM.BoStatusBarMessageType.smt_Error
        //        );
        //    }
        //}

        private void MTXMRCON_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                string cflUID = "";

                if (pVal.ColUID == "CLUSETYP")
                {
                    cflUID = "CFL_USE";
                }
                else if (pVal.ColUID == "CLPOS")
                {
                    cflUID = "CFL_POS";
                }
                else if (pVal.ColUID == "CLITMCOD")
                {
                    cflUID = "CFL_ITEM";
                }
                else
                {
                    return;
                }

                SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);
                SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
                SAPbouiCOM.Condition oCon1 = oCons.Add();

                if (pVal.ColUID == "CLITMCOD")
                {
                    oCon1.Alias = "InvntItem";
                    oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon1.CondVal = "Y";
                }
                else if (pVal.ColUID == "CFL_USE")
                {
                    oCon1.Alias = "U_ACTIVE";
                    oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon1.CondVal = "Y";
                }
                else
                {
                    oCon1.Alias = "U_ACTIVE";
                    oCon1.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon1.CondVal = "Y";
                }

                oCFL.SetConditions(oCons);
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    "CFL condition error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
                );

                BubbleEvent = false;
            }
        }

        private void ETMERHN_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                return;
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string Code = dt.GetValue("empID", 0).ToString().Trim();
            string Name = dt.GetValue("U_FNAME", 0).ToString().Trim();

            SAPbouiCOM.EditText ETCD = (SAPbouiCOM.EditText)oForm.Items.Item("ETMERHN").Specific;
            ETCD.Value = Code;
            SAPbouiCOM.EditText ETNM = (SAPbouiCOM.EditText)oForm.Items.Item("ETMERCNM").Specific;
            ETNM.Value = Name;

        }

        //private void MTXMRCON_ChooseFromListAfter(object sboObject,SAPbouiCOM.SBOItemEventArg pVal)
        //{
        //    SAPbouiCOM.Form oForm = null;

        //    try
        //    {
        //        SAPbouiCOM.ISBOChooseFromListEventArg cflArg =(SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
        //        SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

        //        if (dt == null || dt.Rows.Count == 0)
        //            return;

        //        oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
        //        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
        //        int selectedRow = pVal.Row;

        //        if (selectedRow <= 0 || selectedRow > oMatrix.RowCount)
        //            return;

        //        oForm.Freeze(true);

        //        if (pVal.ColUID == "CLUSETYP")
        //        {
        //            string selectedCode =dt.GetValue("Code", 0).ToString().Trim();
        //            string selectedName =dt.GetValue("Name", 0).ToString().Trim();
        //            SetMatrixValue(oMatrix,"CLUSETYP",selectedRow,selectedCode);
        //            SetMatrixValue(oMatrix,"CLUSDESC",selectedRow,selectedName);
        //        }
        //        else if (pVal.ColUID == "CLPOS")
        //        {
        //            string selectedCode =dt.GetValue("Code", 0).ToString().Trim();
        //            SetMatrixValue( oMatrix, "CLPOS",selectedRow,selectedCode);
        //        }
        //        else if (pVal.ColUID == "CLITMCOD")
        //        {
        //            string itemCode =dt.GetValue("ItemCode", 0).ToString().Trim();
        //            string itemDesc =dt.GetValue("ItemName", 0).ToString().Trim();
        //            string itemUom =dt.GetValue("InvntryUom", 0).ToString().Trim();

        //            SetMatrixValue(oMatrix, "CLITMCOD", selectedRow, itemCode);
        //            SetMatrixValue(oMatrix, "CLITMNAM", selectedRow, itemDesc);
        //            SetMatrixValue(oMatrix, "CLUOM", selectedRow, itemUom);

        //            // Preserve current matrix values before adding a new line.
        //            oMatrix.FlushToDataSource();

        //            AddLineIfLastRowHasValue( oForm,"MTXMRCON","@FIL_DR_CADMFAB","U_ITEMCODE");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Global.GFunc.ShowError($"CAD Merchandise CFL Error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        if (oForm != null)
        //            oForm.Freeze(false);
        //    }
        //}

        private void MTXMRCON_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

                if (dt == null || dt.Rows.Count == 0)
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.DBDataSource db = oForm.DataSources.DBDataSources.Item("@FIL_DR_CADMFAB");

                int selectedRow = pVal.Row;

                if (selectedRow <= 0 || selectedRow > oMatrix.RowCount)
                    return;

                int dbRow = selectedRow - 1;

                oForm.Freeze(true);
                frozen = true;

                // Synchronize existing matrix values before updating the selected datasource record.
                oMatrix.FlushToDataSource();

                if (dbRow < 0 || dbRow >= db.Size)
                {
                    Global.GFunc.ShowError($"Invalid Merchandise Consumption row: {selectedRow}");
                    return;
                }

                if (pVal.ColUID == "CLUSETYP")
                {
                    string selectedCode = dt.GetValue("Code", 0).ToString().Trim();
                    string selectedName = dt.GetValue("Name", 0).ToString().Trim();

                    db.SetValue("U_USETYPE", dbRow, selectedCode);
                    db.SetValue("U_USETYPENM", dbRow, selectedName);

                    oMatrix.LoadFromDataSource();
                }
                else if (pVal.ColUID == "CLPOS")
                {
                    string selectedCode = dt.GetValue("Code", 0).ToString().Trim();

                    db.SetValue("U_POSITION", dbRow, selectedCode);

                    oMatrix.LoadFromDataSource();
                }
                //else if (pVal.ColUID == "CLITMCOD")
                //{
                //    string itemCode = dt.GetValue("ItemCode", 0).ToString().Trim();
                //    string itemDesc = dt.GetValue("ItemName", 0).ToString().Trim();
                //    string itemUom = dt.GetValue("InvntryUom", 0).ToString().Trim();

                //    db.SetValue("U_ITEMCODE", dbRow, itemCode);
                //    db.SetValue("U_ITEMNAME", dbRow, itemDesc);
                //    db.SetValue("U_UOM", dbRow, itemUom);

                //    oMatrix.LoadFromDataSource();

                //    AddLineIfLastRowHasValue(oForm, "MTXMRCON", "@FIL_DR_CADMFAB", "U_ITEMCODE");
                //}
                else if (pVal.ColUID == "CLITMCOD")
                {
                    string itemCode = dt.GetValue("ItemCode", 0).ToString().Trim();
                    string itemDesc = dt.GetValue("ItemName", 0).ToString().Trim();
                    string itemUom = dt.GetValue("InvntryUom", 0).ToString().Trim();

                    db.SetValue("U_ITEMCODE", dbRow, itemCode);
                    db.SetValue("U_ITEMNAME", dbRow, itemDesc);
                    db.SetValue("U_UOM", dbRow, itemUom);

                    // Generate permanent Merchandise row reference.
                    EnsureMerchandiseRowReference(db, dbRow);

                    oMatrix.LoadFromDataSource();

                    AddLineIfLastRowHasValue(oForm,"MTXMRCON","@FIL_DR_CADMFAB","U_ITEMCODE");
                }
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Merchandise CFL Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }

        private void ETDRFTNO_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                return;
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string docNum = dt.GetValue("DocNum", 0).ToString().Trim();
            string docEntry = dt.GetValue("DocEntry", 0).ToString().Trim();
            //ETDONTRY ETDRFTNO
            SAPbouiCOM.EditText ETCD = (SAPbouiCOM.EditText)oForm.Items.Item("ETDRFTNO").Specific;
            ETCD.Value = docNum;
            SAPbouiCOM.EditText ETNM = (SAPbouiCOM.EditText)oForm.Items.Item("ETDONTRY").Specific;
            ETNM.Value = docEntry;

        }

        private void ETDRFTNO_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                string styleCode = ((SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLCD").Specific).Value.Trim();

                if (string.IsNullOrEmpty(styleCode))
                {
                    Application.SBO_Application.StatusBar.SetText(
                        "Please Select Style first.",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Error
                    );
                    BubbleEvent = false;
                    return;
                }

                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                string cflUID = cflArg.ChooseFromListUID;

                if (cflUID == "CFL_DO")
                {
                    SAPbouiCOM.ChooseFromList oCFL = oForm.ChooseFromLists.Item(cflUID);

                    SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
                    SAPbouiCOM.Condition oCon = oCons.Add();

                    oCon.Alias = "U_STYLECODE";
                    oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon.CondVal = styleCode;

                    oCFL.SetConditions(oCons);
                }
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    "Error filtering Style Code: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
                );
                BubbleEvent = false;
            }
        }

        private void ETSTYLCD_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;
                SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

                if (dt == null || dt.Rows.Count == 0)
                    return;

                string styleCode = dt.GetValue("U_STYLECODE", 0).ToString().Trim();
                string styleDesc = dt.GetValue("U_STYLENM", 0).ToString().Trim();
                string styleEntry = dt.GetValue("DocEntry", 0).ToString().Trim();
                string merCode = dt.GetValue("U_MARCHEN", 0).ToString().Trim();
                string merName = dt.GetValue("U_MARCHENN", 0).ToString().Trim();

                ((SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLCD").Specific).Value = styleCode;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETSTYLDS").Specific).Value = styleDesc;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETSTNTRY").Specific).Value = styleEntry;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETMERHN").Specific).Value = merCode;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETMERCNM").Specific).Value = merName;
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {
                // Ignore SAP focus issue [66000-153]
                if (ex.Message.Contains("66000-153"))
                    return;

                Application.SBO_Application.StatusBar.SetText(
                    ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }

        //___________________________________________Validate______________________________________________
        private void GRDCDCON_ValidateAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;

            try
            {
                if (pVal.Row < 0)
                    return;

                if (pVal.ColUID != "Consumption" && pVal.ColUID != "Shrinkage" && pVal.ColUID != "Wastage")
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.Grid oGrid = (SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;

                SAPbouiCOM.DataTable dtCAD =oForm.DataSources.DataTables.Item("DT_CADCN");

                if (oGrid.Rows.Count == 0)
                    return;

                if (pVal.Row >= oGrid.Rows.Count)
                    return;

                int dtRow = oGrid.GetDataTableRowIndex(pVal.Row);

                if (dtRow < 0 || dtRow >= dtCAD.Rows.Count)
                    return;

                oForm.Freeze(true);

                double consumption = 0;
                double shrinkage = 0;
                double wastage = 0;

                double.TryParse(
                    dtCAD.GetValue("Consumption", dtRow).ToString().Trim(),
                    out consumption);

                double.TryParse(
                    dtCAD.GetValue("Shrinkage", dtRow).ToString().Trim(),
                    out shrinkage);

                double.TryParse(
                    dtCAD.GetValue("Wastage", dtRow).ToString().Trim(),
                    out wastage);

                if (consumption < 0)
                {
                    consumption = 0;
                    dtCAD.SetValue("Consumption", dtRow, "0");
                }

                if (shrinkage < 0)
                {
                    shrinkage = 0;
                    dtCAD.SetValue("Shrinkage", dtRow, "0");
                }

                if (wastage < 0)
                {
                    wastage = 0;
                    dtCAD.SetValue("Wastage", dtRow, "0");
                }

                //double totalConsumption =
                //    consumption +
                //    (consumption * shrinkage) +
                //    (consumption * wastage);

                double totalConsumption = consumption + (consumption * wastage / 100);

                dtCAD.SetValue("Total Consumption", dtRow, totalConsumption.ToString("0.######"));
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    "Grid calculation error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
                );
            }
            finally
            {
                if (oForm != null)
                {
                    try
                    {
                        oForm.Freeze(false);
                    }
                    catch
                    {
                    }
                }
            }
        }
        //______________________________________________Grid________________________________________________________________________________
        private void GRDSCLR_DoubleClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                oForm.Freeze(true);

                if (pVal.Row < 0)
                    return;

                string docEntry = ((SAPbouiCOM.EditText)oForm.Items.Item("ETDONTRY").Specific).Value.Trim();

                if (string.IsNullOrWhiteSpace(docEntry))
                {
                    Application.SBO_Application.MessageBox("Please select Draft Order first.");
                    return;
                }

                SAPbouiCOM.Grid grdClr = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSCLR").Specific;
                int dtRow = grdClr.GetDataTableRowIndex(pVal.Row);

                if (dtRow < 0)
                    return;

                SAPbouiCOM.DataTable dtClr = oForm.DataSources.DataTables.Item("DT_CLR");

                string colourCode = dtClr.GetValue("Colour Code", dtRow).ToString().Trim();

                if (string.IsNullOrWhiteSpace(colourCode))
                {
                    Application.SBO_Application.MessageBox("Colour Code not found.");
                    return;
                }

                // Set selected colour code
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETSLCLR").Specific).Value = colourCode;

                string query = $@"
                                SELECT 
                                    T0.""U_FGSIZE"" AS ""Size Code"",
                                    T1.""Name""     AS ""Size Name"",
                                    SUM(T0.""Quantity"") AS ""Quantity""
                                FROM ""QUT1"" T0
                                LEFT JOIN ""@FIL_MH_SIZEMSTR"" T1
                                    ON T0.""U_FGSIZE"" = T1.""Code""
                                WHERE T0.""DocEntry"" = '{docEntry}'
                                  AND IFNULL(T0.""U_FGCOLOUR"", '') = '{colourCode.Replace("'", "''")}'
                                  AND IFNULL(T0.""U_FGSIZE"", '') <> ''
                                GROUP BY 
                                    T0.""U_FGSIZE"",
                                    T1.""Name""
                                ORDER BY 
                                    T0.""U_FGSIZE"" ";

                SAPbouiCOM.DataTable dtSize = oForm.DataSources.DataTables.Item("DT_SIZE");
                dtSize.ExecuteQuery(query);

                SAPbouiCOM.Grid grdSize = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSIZE").Specific;
                grdSize.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                Application.SBO_Application.MessageBox("Colour selection failed: " + ex.Message);
            }
            finally
            {
                if (oForm != null)
                    oForm.Freeze(false);
            }
        }

        //___________________________________________Matrix_________________________________________________________________________________

        private void MTXCDCLR_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (pVal.Row <= 0)
                    return;

                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;
                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;
                SAPbouiCOM.EditText selectedColour = (SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific;

                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D" ||
                    oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE ||
                    oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                if (pVal.Row > colours.RowCount)
                    return;

                if (!CheckCADGridSaved(oForm))
                    return;

                string colour = MatrixText(colours, "CLCLRCOD", pVal.Row);

                if (string.IsNullOrWhiteSpace(colour) || IsAllCADColour(colour))
                    return;

                if (!chk.Checked && string.Equals(selectedColour.Value.Trim(), colour, StringComparison.OrdinalIgnoreCase))
                    return;

                chk.Checked = false;
                selectedColour.Value = colour;

                DisableAllGridColumns((SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific);
                ResetCADLoadedScope(oForm);

                UpdateCADLoadButtonState(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Colour Selection Error: {ex.Message}");
            }
        }


        private void MTXCDCLR_DoubleClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                if (pVal.Row <= 0)
                    return;

                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D" ||
                    oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE ||
                    oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                    return;

                if (!CheckCADGridSaved(oForm))
                    return;

                SAPbouiCOM.Matrix mtx = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;
                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;

                if (pVal.Row > mtx.RowCount)
                    return;

                string colour = MatrixText(mtx, "CLCLRCOD", pVal.Row);

                if (string.IsNullOrWhiteSpace(colour) || IsAllCADColour(colour))
                    return;

                oForm.Freeze(true);
                frozen = true;

                ResetCADLoadedScope(oForm);
                DisableAllGridColumns((SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific);

                LoadCADConsumptionByBaseColour(oForm, colour);

                if (ReadCADGrid(oForm).Count == 0)
                {
                    Global.GFunc.ShowError("No applicable Merchandise items found for the selected colour.");
                    return;
                }

                _cadLoadedScope[oForm.UniqueID] = colour;

                chk.Checked = false;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific).Value = colour;

                UpdateCADLoadButtonState(oForm);
                SetCADConsumptionGridEditableForColour(oForm);

                oForm.Items.Item("BTNSAVE").Enabled = true;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"MTXCDCLR Double Click Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }


        //__________________________________________User Define____________________________________________

        private static void ResetCADLoadedScope(SAPbouiCOM.Form oForm)
        {
            _cadLoadedScope.Remove(oForm.UniqueID);
            oForm.Items.Item("BTNSAVE").Enabled = false;
        }


        private void ApplyCADViewMode(SAPbouiCOM.Form oForm)
        {
            try
            {
                SAPbouiCOM.DBDataSource headerDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                string status = headerDB.GetValue("U_STATUS", 0).Trim();

                if (status != "C")
                    return;

                // Disable data-changing action buttons.
                string[] buttons = { "BTNFETCH", "BTNLDCLR", "BTNLDCAD", "BTNSAVE", "BTNRFRSH" };

                foreach (string buttonUID in buttons)
                {
                    oForm.Items.Item(buttonUID).Enabled = false;
                }

                // Disable data-entry matrices.
                oForm.Items.Item("MTXMRCON").Enabled = false;
                oForm.Items.Item("MTXCDCON").Enabled = false;
                oForm.Items.Item("MTXCDCLR").Enabled = false;

                // Disable editing in the CAD consumption grid.
                SAPbouiCOM.Grid cadGrid =
                    (SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;

                DisableAllGridColumns(cadGrid);

                // Prevent status changes.
                oForm.Items.Item("CBSTATUS").Enabled = false;

                // Disable header editing.
                oForm.Items.Item("ETREMRKS").Enabled = false;
                oForm.Items.Item("CHKALCLR").Enabled = false;
                oForm.Items.Item("ETMERHN").Enabled = false;
                // Apply read-only mode for confirmed documents.
                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                {
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_VIEW_MODE;
                }

                // Restore standard SAP navigation menus.
                oForm.EnableMenu("1282", true);  // Add
                oForm.EnableMenu("1281", true);  // Find

                // Disable data modification menus.
                oForm.EnableMenu("1283", false); // Remove
                oForm.EnableMenu("1287", false); // Duplicate
                oForm.EnableMenu("1292", false); // Add Row
                oForm.EnableMenu("1293", false); // Delete Row
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"CAD View Mode Error: {ex.Message}");
            }
        }


        public static void ApplyCADAddMode(SAPbouiCOM.Form oForm)
        {
            try
            {
                if (oForm.Mode != SAPbouiCOM.BoFormMode.fm_ADD_MODE)
                    return;

                // Restore controls for a new CAD document.
                Global.GFunc.SetItemsEnabled(
                    oForm,
                    true,
                    "1",
                    "2",
                    "CBSTATUS",
                    "CBSERIES",
                    "ETDOCDAT",
                    "ETSTYLCD",
                    "ETDRFTNO",
                    "ETMERHN",
                    "MTXMRCON",
                    "MTXCDCON",
                    "MTXCDCLR",
                    "GRDCDCON",
                    "BTNFETCH",
                    "BTNLDCLR",
                    "BTNLDCAD",
                    "BTNSAVE",
                    "ETREMRKS",
                    "CHKALCLR"
                );

                // Preserve read-only fields.
                Global.GFunc.SetItemsEnabled(
                    oForm,
                    false,
                    "ETDOCNUM",
                    "ETSTYLDS",
                    "ETMERCNM",
                    "ETSLCLR",
                    "ETCDCLR"
                );

                // Initialize new document status.
                SAPbouiCOM.DBDataSource headerDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                headerDB.SetValue("U_STATUS", 0, "D");

                headerDB.SetValue("U_CHKALLCLR", 0, "N");

                ((SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific).Checked = false;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific).Value = "";

                oForm.Items.Item("BTNLDCAD").Enabled = false;
                oForm.Items.Item("BTNSAVE").Enabled = false;
                oForm.Items.Item("BTNRFRSH").Enabled = false;

                SAPbouiCOM.ComboBox statusCombo =(SAPbouiCOM.ComboBox)oForm.Items.Item("CBSTATUS").Specific;

                statusCombo.Select("D", SAPbouiCOM.BoSearchKey.psk_ByValue);

                //// Clear previous document's tracking information.
                //_cadDeleteContext.Remove(oForm.UniqueID);
                //_cadGridBaseline.Remove(oForm.UniqueID);

                //// Initially keep CAD grid columns locked.
                //SAPbouiCOM.Grid oGrid =(SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;

                //for (int i = 0; i < oGrid.Columns.Count; i++)
                //{
                //    oGrid.Columns.Item(i).Editable = false;
                //}
                // Clear previous document's working data and tracking information.
                ClearCADWorkingGrid(oForm);

                oForm.DataSources.DataTables.Item("DT_CLR").Rows.Clear();
                oForm.DataSources.DataTables.Item("DT_SIZE").Rows.Clear();

                ((SAPbouiCOM.EditText)oForm.Items.Item("ETSLCLR").Specific).Value = "";


            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Add Mode Error: {ex.Message}");
            }
        }

        private void RestoreCADStatusToDraft(SAPbouiCOM.Form oForm)
        {
            try
            {
                _isStatusReverting = true;

                SAPbouiCOM.DBDataSource headerDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                headerDB.SetValue("U_STATUS", 0, "D");

                SAPbouiCOM.ComboBox statusCombo =
                    (SAPbouiCOM.ComboBox)oForm.Items.Item("CBSTATUS").Specific;

                statusCombo.Select(
                    "D",
                    SAPbouiCOM.BoSearchKey.psk_ByValue);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"CAD Status Restore Error: {ex.Message}");
            }
            finally
            {
                _isStatusReverting = false;
            }
        }

        private bool ValidateCADConfirmation(SAPbouiCOM.Form oForm)
        {
            try
            {
                SAPbouiCOM.Matrix merchMatrix =
                    (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;

                SAPbouiCOM.Matrix cadMatrix =
                    (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;

                merchMatrix.FlushToDataSource();
                cadMatrix.FlushToDataSource();

                SAPbouiCOM.DBDataSource merchDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DR_CADMFAB");

                SAPbouiCOM.DBDataSource cadDB =
                    oForm.DataSources.DBDataSources.Item("@FIL_DR_CADFABCN");

                bool hasMerchandise = false;
                bool hasCADConsumption = false;

                // Check Merchandise Consumption
                for (int i = 0; i < merchDB.Size; i++)
                {
                    string itemCode = merchDB.GetValue("U_ITEMCODE", i).Trim();

                    if (!string.IsNullOrWhiteSpace(itemCode))
                    {
                        hasMerchandise = true;
                        break;
                    }
                }

                if (!hasMerchandise)
                {
                    Application.SBO_Application.MessageBox(
                        "Confirmation failed.\n\n" +
                        "Please enter at least one valid item in Merchandise Consumption.",
                        1,
                        "OK");

                    return false;
                }

                // Check CAD Consumption
                for (int i = 0; i < cadDB.Size; i++)
                {
                    string itemCode = cadDB.GetValue("U_ITEMCODE", i).Trim();

                    if (!string.IsNullOrWhiteSpace(itemCode))
                    {
                        hasCADConsumption = true;
                        break;
                    }
                }

                if (!hasCADConsumption)
                {
                    Application.SBO_Application.MessageBox(
                        "Confirmation failed.\n\n" +
                        "Please enter at least one valid item in CAD Consumption.",
                        1,
                        "OK");

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"CAD Confirmation Validation Error: {ex.Message}");

                return false;
            }
        }

        private void LoadCADConsumptionDetails(string formUID)
        {
            SAPbouiCOM.Form oForm = null;
            try
            {
                oForm = Application.SBO_Application.Forms.Item(formUID);
                oForm.Freeze(true);
                SAPbouiCOM.DataTable dt = EnsureCADGridSchema(oForm);
                SAPbouiCOM.Matrix mtx = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;
                mtx.FlushToDataSource();
                var records = ReadStoredCAD(oForm);
                FillCADGrid(oForm, records, false);

                SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETCDCLR").Specific).Value = chk.Checked ? "ALLColour" : "";
                ResetCADLoadedScope(oForm);

                RememberCADGrid(oForm);
                DisableAllGridColumns((SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific);
            }
            catch (Exception ex) { Global.GFunc.ShowError($"CAD consumption load error: {ex.Message}"); }
            finally { if (oForm != null) oForm.Freeze(false); }
        }

        public static void DisableAllGridColumns(SAPbouiCOM.Grid oGrid)
        {
            for (int i = 0; i < oGrid.Columns.Count; i++)
            {
                oGrid.Columns.Item(i).Editable = false;
            }
        }

        

        private void LoadHeaderColourSizeInfo(string formUID)
        {
            SAPbouiCOM.Form oForm = null;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(formUID);
                oForm.Freeze(true);

                string docEntry =
                    ((SAPbouiCOM.EditText)oForm.Items.Item("ETDONTRY").Specific).Value.Trim();

                if (string.IsNullOrEmpty(docEntry))
                    return;

                // Set selected colour text
                ((SAPbouiCOM.EditText)oForm.Items.Item("ETSLCLR").Specific).Value = "ALL Colour";

                SAPbouiCOM.Grid grdColour = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSCLR").Specific;
                SAPbouiCOM.Grid grdSize = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSIZE").Specific;
                SAPbouiCOM.DataTable dtColour = oForm.DataSources.DataTables.Item("DT_CLR");
                SAPbouiCOM.DataTable dtSize = oForm.DataSources.DataTables.Item("DT_SIZE");

                string colourQuery = $@"
                                        SELECT DISTINCT
                                            T0.""U_FGCOLOUR"" AS ""Colour Code"",
                                            T0.""U_FGCOLRNM"" AS ""Colour Name""
                                        FROM ""QUT1"" T0
                                        WHERE T0.""DocEntry"" = '{docEntry}'
                                          AND IFNULL(T0.""U_FGCOLOUR"", '') <> ''
                                        ORDER BY
                                            T0.""U_FGCOLOUR""";

                string sizeQuery = $@"
                                        SELECT
                                            T0.""U_FGSIZE""        AS ""Size Code"",
                                            T1.""Name""            AS ""Size Name"",
                                            SUM(T0.""Quantity"")   AS ""Quantity""
                                        FROM ""QUT1"" T0
                                        LEFT JOIN ""@FIL_MH_SIZEMSTR"" T1
                                            ON T0.""U_FGSIZE"" = T1.""Code""
                                        WHERE T0.""DocEntry"" = '{docEntry}'
                                          AND IFNULL(T0.""U_FGSIZE"", '') <> ''
                                        GROUP BY
                                            T0.""U_FGSIZE"",
                                            T1.""Name""
                                        ORDER BY
                                            T0.""U_FGSIZE""";

                dtColour.ExecuteQuery(colourQuery);
                grdColour.DataTable = dtColour;

                dtSize.ExecuteQuery(sizeQuery);
                grdSize.DataTable = dtSize;

                grdColour.AutoResizeColumns();
                grdSize.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    "Header colour/size load error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
                );
            }
            finally
            {
                if (oForm != null)
                    oForm.Freeze(false);
            }
        }


        private void SetMatrixValue(SAPbouiCOM.Matrix matrix, string colUID, int row, string value)
        {
            ((SAPbouiCOM.EditText)matrix.Columns.Item(colUID).Cells.Item(row).Specific).Value = value;
        }

        private void ReArrangeMatrixLineId(SAPbouiCOM.Matrix matrix)
        {
            for (int i = 1; i <= matrix.RowCount; i++)
            {
                SetMatrixValue(matrix, "#", i, i.ToString());
            }
        }

        private static bool ValidateMerchandiseItems(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.Matrix matrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;

            for (int i = 1; i <= matrix.RowCount; i++)
            {
                if (!string.IsNullOrWhiteSpace(MatrixText(matrix, "CLITMCOD", i)))
                    return true;
            }

            Global.GFunc.ShowError("Please enter at least one Merchandise Consumption item.");
            return false;
        }

        private bool ValidateForm(ref SAPbouiCOM.Form oForm, ref bool BubbleEvent)
        {
            BubbleEvent = false;
            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE || oForm.Mode == SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
            {
                string styleCode = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN").GetValue("U_STYLECODE", 0).Trim();
                string draftOrder = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN").GetValue("U_SQNO", 0).Trim();
                string docNum = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN").GetValue("DocNum", 0).Trim();
                string merc = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN").GetValue("U_MRCHDNID", 0).Trim();


                if (styleCode == "")
                {
                    Global.GFunc.ShowError("Enter Style Code");
                    oForm.ActiveItem = "ETSTYLCD";
                    return BubbleEvent = false;
                }
                if (draftOrder == "")
                {
                    Global.GFunc.ShowError("Enter Draft Order ");
                    oForm.ActiveItem = "ETDRFTNO";
                    return BubbleEvent = false;
                }
                if (docNum == "")
                {
                    Global.GFunc.ShowError("Enter DocNum ");
                    return BubbleEvent = false;
                }
                if (string.IsNullOrWhiteSpace(merc) || merc == "0")
                {
                    Global.GFunc.ShowError("Enter Merchandiser");

                    if (oForm.Items.Item("ETMERHN").Enabled)
                        oForm.ActiveItem = "ETMERHN";

                    return BubbleEvent = false;
                }


                if (!CheckCADGridSaved(oForm)) return BubbleEvent = false;
                if (!ValidateMerchandiseItems(oForm)) return BubbleEvent = false;
                if (!ValidateCADColourConsistency(oForm)) return BubbleEvent = false;

                // Validate permanent Merchandise row references.
                if (!ValidateMerchandiseRowReferences(oForm))
                    return BubbleEvent = false;

                PreventEmptyLastRow(oForm, "@FIL_DR_CADMFAB", MTXMRCON, "U_ITEMCODE");
                PreventEmptyLastRow(oForm, "@FIL_DR_CADFABCL", MTXCDCLR, "U_COLORCODE");
                PreventEmptyLastRow(oForm, "@FIL_DR_CADFABCN", MTXCDCON, "U_ITEMCODE");
                BubbleEvent = true;
            }

            return BubbleEvent;
        }

        //private void SetCADConsumptionGridEditableForColour(SAPbouiCOM.Form oForm)
        //{
        //    SAPbouiCOM.Grid oGrid =
        //        (SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;

        //    // First enable all columns
        //    for (int i = 0; i < oGrid.Columns.Count; i++)
        //    {
        //        oGrid.Columns.Item(i).Editable = true;
        //    }

        //    // Then disable only these columns
        //    SetGridColumnEditable(oGrid, "BSCLR", false);
        //    SetGridColumnEditable(oGrid, "Total Consumption", false);
        //    SetGridColumnEditable(oGrid, "Item Desc", false);
        //    SetGridColumnEditable(oGrid, "UoM", false);
        //    SetGridColumnEditable(oGrid, "UseType Desc", false);
        //}

        public static void SetCADConsumptionGridEditableForColour(SAPbouiCOM.Form oForm)
        {
            try
            {
                SAPbouiCOM.Grid oGrid =(SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;
                SAPbouiCOM.DBDataSource headerDB =oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
                
                string status = headerDB.GetValue("U_STATUS", 0).Trim();
                // Disable all columns initially.
                DisableAllGridColumns(oGrid);

                // Allow editing only for Draft documents.
                if (status != "D" ||
                    oForm.Mode == SAPbouiCOM.BoFormMode.fm_VIEW_MODE ||
                    oForm.Mode == SAPbouiCOM.BoFormMode.fm_FIND_MODE)
                {
                    return;
                }

                // Enable only the permitted input columns.
                SetGridColumnEditable(oGrid, "Consumption", true);
                //SetGridColumnEditable(oGrid, "Shrinkage", true);
                SetGridColumnEditable(oGrid, "Wastage", true);
                SetGridColumnEditable(oGrid, "Remarks", true);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"CAD Grid Editability Error: {ex.Message}");
            }
        }


        public static void SetGridColumnEditable(SAPbouiCOM.Grid oGrid, string colUID, bool editable)
        {
            try
            {
                oGrid.Columns.Item(colUID).Editable = editable;
            }
            catch
            {
                // Column not found, ignore
            }
        }

        private void LoadCADConsumptionByBaseColour(SAPbouiCOM.Form oForm,string colourCode)
        {
            SAPbouiCOM.Matrix merch =(SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;

            SAPbouiCOM.Matrix colours =(SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;

            SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;

            merch.FlushToDataSource();
            stored.FlushToDataSource();

            var existing = ReadStoredCAD(oForm);

            // Historical records must be initialized before reference-based loading.
            bool hasMissingReferences = existing.Any(x => string.IsNullOrWhiteSpace(x["MerchRef"]));

            if (hasMissingReferences)
            {
                throw new InvalidOperationException(
                    "Historical CAD records contain missing Merchandise references. " +
                    "Reference initialization is required before loading CAD.");
            }

            var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Validate source Merchandise references.
            for (int row = 1; row <= merch.RowCount; row++)
            {
                string itemCode =MatrixText(merch, "CLITMCOD", row);

                if (string.IsNullOrWhiteSpace(itemCode))
                    continue;

                string merchRef =MatrixText(merch, "CLROWREF", row);

                if (string.IsNullOrWhiteSpace(merchRef))
                {
                    throw new InvalidOperationException($"Merchandise reference is missing at row {row}.");
                }

                if (!references.Add(merchRef))
                {
                    throw new InvalidOperationException($"Duplicate Merchandise reference found at row {row}.");
                }
            }

            var groups = ReadCADColours(colours);
            bool isAll = IsAllCADColour(colourCode);

            var selectedGroups = isAll
                ? groups.Where(x => !IsAllCADColour(x)).ToList()
                : new List<string> { colourCode };

            var result = new List<Dictionary<string, string>>();

            foreach (string group in selectedGroups)
            {
                bool wantChecked = !IsNoCADColour(group);

                for (int row = 1; row <= merch.RowCount; row++)
                {
                    string code =MatrixText(merch, "CLITMCOD", row);
                    if (string.IsNullOrWhiteSpace(code))
                        continue;

                    if (IsMerchChecked(merch, row) != wantChecked)
                        continue;

                    string merchRef =MatrixText(merch, "CLROWREF", row);

                    // Match using permanent Merchandise reference and colour.
                    var matches = existing
                        .Where(x => SameCADReference(x, group, merchRef))
                        .ToList();

                    // Prevent ambiguous saved CAD records.
                    if (matches.Count > 1)
                    {
                        throw new InvalidOperationException($"Duplicate CAD records found for item {code} " + $"and colour {group}.");
                    }

                    var saved = matches.FirstOrDefault();
                    if (saved != null)
                    {
                        result.Add(new Dictionary<string, string>(saved));
                    }
                    else
                    {
                        result.Add(NewCADFromMerch(merch, row, group));
                    }
                }
            }
            FillCADGrid(oForm, result, false);
            RememberCADGrid(oForm);
        }


        private void LoadAllColourCAD(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
            SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;
            SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;

            merch.FlushToDataSource();
            stored.FlushToDataSource();

            var groups = ReadCADColours(colours);
            var physicalColours = groups.Where(x => !IsAllCADColour(x) && !IsNoCADColour(x)).ToList();

            if (physicalColours.Count == 0)
                throw new InvalidOperationException("Please load available CAD colours first.");

            var existing = ReadStoredCAD(oForm);

            if (existing.Any(x => string.IsNullOrWhiteSpace(x["MerchRef"])))
                throw new InvalidOperationException("Historical CAD references must be initialized before loading CAD.");

            var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var result = new List<Dictionary<string, string>>();

            for (int row = 1; row <= merch.RowCount; row++)
            {
                string itemCode = MatrixText(merch, "CLITMCOD", row);

                if (string.IsNullOrWhiteSpace(itemCode))
                    continue;

                string merchRef = MatrixText(merch, "CLROWREF", row);

                if (string.IsNullOrWhiteSpace(merchRef))
                    throw new InvalidOperationException($"Merchandise reference is missing at row {row}.");

                if (!references.Add(merchRef))
                    throw new InvalidOperationException($"Duplicate Merchandise reference found at row {row}.");

                string colour = IsMerchChecked(merch, row) ? "ALLColour" : "NoColour";

                if (IsNoCADColour(colour) && !groups.Any(IsNoCADColour))
                    throw new InvalidOperationException("NoColour is missing. Please click Load Colour first.");

                var matches = existing.Where(x => string.Equals(x["MerchRef"], merchRef, StringComparison.OrdinalIgnoreCase) && (IsAllCADColour(colour) ? IsAllCADColour(x["BSCLR"]) : IsNoCADColour(x["BSCLR"]))).ToList();

                if (matches.Count > 1)
                    throw new InvalidOperationException($"Duplicate CAD references found for item {itemCode} and colour {colour}.");

                var saved = matches.FirstOrDefault();

                if (saved != null)
                {
                    var record = new Dictionary<string, string>(saved);
                    record["BSCLR"] = colour;
                    result.Add(record);
                }
                else
                {
                    result.Add(NewCADFromMerch(merch, row, colour));
                }
            }

            if (result.Count == 0)
                throw new InvalidOperationException("No valid Merchandise Consumption items found.");

            FillCADGrid(oForm, result, false);
            RememberCADGrid(oForm);
        }

        private void PreventEmptyLastRow(SAPbouiCOM.Form oForm, string dbDatasourceUID, SAPbouiCOM.Matrix matrix, string columnName)
        {
            SAPbouiCOM.DBDataSource oDB = oForm.DataSources.DBDataSources.Item(dbDatasourceUID);

            matrix.FlushToDataSource();

            while (oDB.Size > 0)
            {
                int lastIndex = oDB.Size - 1;
                string lastValue = oDB.GetValue(columnName, lastIndex).Trim();

                if (!string.IsNullOrWhiteSpace(lastValue) && lastValue != "0.0")
                    break;

                oDB.RemoveRecord(lastIndex);
            }

            matrix.LoadFromDataSource();
        }

        public static void AddLineIfLastRowHasValue(SAPbouiCOM.Form oForm,string matrixID,string dbTable,string columnName)
        {
            try
            {
                SAPbouiCOM.Matrix matrix = (SAPbouiCOM.Matrix)oForm.Items.Item(matrixID).Specific;
                SAPbouiCOM.DBDataSource db = oForm.DataSources.DBDataSources.Item(dbTable);
                matrix.FlushToDataSource();
                int dbRowCount = db.Size;
                if (dbRowCount == 0)
                {
                    Global.GFunc.SetNewLine(matrix, db, 1, "");
                    return;
                }
                int lastDbRow = dbRowCount - 1;
                string lastValue = db.GetValue(columnName, lastDbRow).Trim();
                if (!string.IsNullOrEmpty(lastValue) && !lastValue.Equals("0.0"))
                {
                    Global.GFunc.SetNewLine(matrix, db, dbRowCount + 1, "");
                }
            }
            catch (Exception ex)
            {
                Application.SBO_Application.MessageBox("AddLineIfLastRowHasValue Error: " + ex.Message);
            }
        }
        

        private void AutoResizeAllMatrixAndGridColumns(SAPbouiCOM.Form oForm)
        {
            // Header Size Grid
            try
            {
                SAPbouiCOM.Grid grdSize = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSIZE").Specific;
                grdSize.AutoResizeColumns();
            }
            catch { }

            // CAD Consumption Grid
            try
            {
                SAPbouiCOM.Grid grdCad = (SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific;
                grdCad.AutoResizeColumns();
            }
            catch { }

            // Merchandise Consumption Matrix
            try
            {
                SAPbouiCOM.Matrix mtxMer = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
                mtxMer.AutoResizeColumns();
            }
            catch { }

            // CAD Colour Matrix
            try
            {
                SAPbouiCOM.Matrix mtxClr = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;
                mtxClr.AutoResizeColumns();
            }
            catch { }

            // Temporary Matrix
            try
            {
                SAPbouiCOM.Matrix mtxTemp = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;
                mtxTemp.AutoResizeColumns();
            }
            catch { }

            // Header Colour Grid
            try
            {
                SAPbouiCOM.Grid grdClr = (SAPbouiCOM.Grid)oForm.Items.Item("GRDSCLR").Specific;
                grdClr.Columns.Item("Colour Code").Width = 90;
                grdClr.Columns.Item("Colour Name").Width = 120;
            }
            catch { }

            //// CAD Colour Matrix
            //try
            //{
            //    SAPbouiCOM.Matrix mtxCdClr = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;
            //    mtxCdClr.Columns.Item("CLCLRCOD").Width = 90;
            //    mtxCdClr.Columns.Item("CLCLRNAM").Width = 125;
            //}
            //catch { }

            // CAD Colour Matrix - Dynamic Column Resize
            try
            {
                SAPbouiCOM.Matrix mtxCdClr = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;

                int matrixWidth = mtxCdClr.Item.Width;
                int rowNumberWidth = 25;
                int scrollbarSpace = 20;
                int availableWidth = Math.Max(100, matrixWidth - rowNumberWidth - scrollbarSpace);

                int colourCodeWidth = (int)(availableWidth * 0.45);
                int colourNameWidth = availableWidth - colourCodeWidth;

                mtxCdClr.Columns.Item("#").Width = rowNumberWidth;
                mtxCdClr.Columns.Item("CLCLRCOD").Width = colourCodeWidth;
                mtxCdClr.Columns.Item("CLCLRNAM").Width = colourNameWidth;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Colour Matrix Resize Error: {ex.Message}");
            }
        }

        private void CADFolder_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                oForm.Freeze(true);
                frozen = true;

                SAPbouiCOM.Item folderMer = oForm.Items.Item("FOLMERCON");
                SAPbouiCOM.Item folderCad = oForm.Items.Item("FOLCANCN");

                folderMer.Width = 210;
                folderCad.Width = 165;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Folder Resize Error: {ex.Message}");
            }
            finally
            {
                if (frozen && oForm != null)
                    oForm.Freeze(false);
            }
        }





        // ================= CAD COLOUR / CONSUMPTION HELPERS =================

        private static void UpdateCADLoadButtonState(SAPbouiCOM.Form oForm)
        {
            SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");
            SAPbouiCOM.CheckBox chk = (SAPbouiCOM.CheckBox)oForm.Items.Item("CHKALCLR").Specific;
            SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;

            string status = headerDB.GetValue("U_STATUS", 0).Trim();

            bool editable = status == "D" &&
                            (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE ||
                             oForm.Mode == SAPbouiCOM.BoFormMode.fm_UPDATE_MODE ||
                             oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE);

            bool hasColours = ReadCADColours(colours).Any(x => !IsAllCADColour(x) && !IsNoCADColour(x));

            oForm.Items.Item("BTNLDCAD").Enabled = editable && chk.Checked && hasColours;
        }

        private static void ClearCADWorkingGrid(SAPbouiCOM.Form oForm)
        {
            FillCADGrid(oForm, new List<Dictionary<string, string>>(), false);
            DisableAllGridColumns((SAPbouiCOM.Grid)oForm.Items.Item("GRDCDCON").Specific);

            RememberCADGrid(oForm);

            // oForm.Items.Item("BTNSAVE").Enabled = false;
            ResetCADLoadedScope(oForm);
            _cadDeleteContext.Remove(oForm.UniqueID);
            oForm.EnableMenu("1293", false);
        }

        private static void EnsureMerchandiseRowReference(SAPbouiCOM.DBDataSource db, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= db.Size)
                return;

            string itemCode = db.GetValue("U_ITEMCODE", rowIndex).Trim();

            if (string.IsNullOrWhiteSpace(itemCode))
                return;

            string rowRef = db.GetValue("U_ROWREF", rowIndex).Trim();

            // Generate reference only if it does not already exist.
            if (string.IsNullOrWhiteSpace(rowRef))
            {
                db.SetValue("U_ROWREF",rowIndex,Guid.NewGuid().ToString("N"));
            }
        }

        private static bool ValidateMerchandiseRowReferences(SAPbouiCOM.Form oForm)
        {
            try
            {
                SAPbouiCOM.Matrix matrix =(SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.DBDataSource db =oForm.DataSources.DBDataSources.Item("@FIL_DR_CADMFAB");

                matrix.FlushToDataSource();

                var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < db.Size; i++)
                {
                    string itemCode =db.GetValue("U_ITEMCODE", i).Trim();

                    // Ignore empty merchandise rows.
                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    // Ensure a permanent reference exists.
                    EnsureMerchandiseRowReference(db, i);

                    string rowRef = db.GetValue("U_ROWREF", i).Trim();

                    // Prevent duplicate merchandise references.
                    if (!references.Add(rowRef))
                    {
                        Global.GFunc.ShowError($"Duplicate Merchandise Row Reference found at row {i + 1}.");
                        return false;
                    }
                }
                matrix.LoadFromDataSource();

                return true;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"Merchandise Reference Validation Error: {ex.Message}");

                return false;
            }
        }

        private static bool InitializeHistoricalCADReferences(SAPbouiCOM.Form oForm)
        {
            try
            {
                SAPbouiCOM.DBDataSource headerDB = oForm.DataSources.DBDataSources.Item("@FIL_DH_CADFABCN");

                // Never modify confirmed documents.
                if (headerDB.GetValue("U_STATUS", 0).Trim() != "D")
                    return true;

                if (oForm.Mode != SAPbouiCOM.BoFormMode.fm_OK_MODE && oForm.Mode != SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
                    return true;

                SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCON").Specific;

                SAPbouiCOM.DBDataSource merchDB = oForm.DataSources.DBDataSources.Item("@FIL_DR_CADMFAB");
                SAPbouiCOM.DBDataSource cadDB = oForm.DataSources.DBDataSources.Item("@FIL_DR_CADFABCN");

                merch.FlushToDataSource();
                stored.FlushToDataSource();

                var merchReferences = new Dictionary<int, string>();
                var cadReferences = new Dictionary<int, string>();
                var uniqueReferences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                bool hasChanges = false;

                // Prepare Merchandise references without changing datasource.
                for (int i = 0; i < merchDB.Size; i++)
                {
                    string itemCode = merchDB.GetValue("U_ITEMCODE", i).Trim();

                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    string rowRef = merchDB.GetValue("U_ROWREF", i).Trim();

                    if (string.IsNullOrWhiteSpace(rowRef))
                    {
                        rowRef = Guid.NewGuid().ToString("N");
                        hasChanges = true;
                    }

                    if (!uniqueReferences.Add(rowRef))
                        throw new InvalidOperationException($"Duplicate Merchandise reference at row {i + 1}.");

                    merchReferences.Add(i, rowRef);
                }

                var uniqueCADKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Prepare CAD reference mappings.
                for (int i = 0; i < cadDB.Size; i++)
                {
                    string itemCode = cadDB.GetValue("U_ITEMCODE", i).Trim();

                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    string useType = cadDB.GetValue("U_USETYPE", i).Trim();
                    string position = cadDB.GetValue("U_POSITION", i).Trim();
                    string colour = cadDB.GetValue("U_BASECLR", i).Trim();
                    string merchRef = cadDB.GetValue("U_MERREF", i).Trim();

                    if (string.IsNullOrWhiteSpace(colour))
                        throw new InvalidOperationException($"Missing colour in CAD row {i + 1}.");

                    if (string.IsNullOrWhiteSpace(merchRef))
                    {
                        var matches = merchReferences.Keys.Where(j =>
                            string.Equals(merchDB.GetValue("U_ITEMCODE", j).Trim(), itemCode, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(merchDB.GetValue("U_USETYPE", j).Trim(), useType, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(merchDB.GetValue("U_POSITION", j).Trim(), position, StringComparison.OrdinalIgnoreCase) &&
                            IsMerchChecked(merch, j + 1) != IsNoCADColour(colour)).ToList();

                        if (matches.Count == 0)
                            throw new InvalidOperationException($"No matching Merchandise row found for CAD row {i + 1}, Item: {itemCode}.");

                        if (matches.Count > 1)
                            throw new InvalidOperationException($"Multiple Merchandise rows match CAD row {i + 1}, Item: {itemCode}. Manual reconciliation required.");

                        merchRef = merchReferences[matches[0]];
                        hasChanges = true;
                    }

                    if (!uniqueReferences.Contains(merchRef))
                        throw new InvalidOperationException($"Invalid Merchandise reference in CAD row {i + 1}.");

                    string key = merchRef + "|" + (IsAllCADColour(colour) ? "ALLColour" : colour);

                    if (!uniqueCADKeys.Add(key))
                        throw new InvalidOperationException($"Duplicate CAD reference found for item {itemCode} and colour {colour}.");

                    cadReferences.Add(i, merchRef);
                }

                // No modification required for initialized documents.
                if (!hasChanges)
                    return true;

                // Apply references only after all validations pass.
                foreach (var entry in merchReferences)
                    merchDB.SetValue("U_ROWREF", entry.Key, entry.Value);

                foreach (var entry in cadReferences)
                    cadDB.SetValue("U_MERREF", entry.Key, entry.Value);

                merch.LoadFromDataSource();
                stored.LoadFromDataSource();

                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                Application.SBO_Application.StatusBar.SetText("Historical CAD references initialized. Click SAP Update to save.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);

                return true;
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"Historical CAD Reference Error: {ex.Message}");
                return false;
            }
        }


        private void ApplyCADDraftMode(SAPbouiCOM.Form oForm)
        {
            // Restore normal mode for an existing Draft document.
            oForm.Mode = SAPbouiCOM.BoFormMode.fm_OK_MODE;

            // Restore editable controls.
            Global.GFunc.SetItemsEnabled(
                oForm,
                true,
                "1",
                "2",
                "CBSTATUS",
                "MTXMRCON",
                "MTXCDCON",
                "MTXCDCLR",
                "GRDCDCON",
                "BTNFETCH",
                "BTNLDCLR",
                "BTNLDCAD",
                "BTNSAVE",
                "ETREMRKS",
                "CHKALCLR"
            );

            // Preserve existing read-only header fields.
            // Preserve existing read-only header fields.
            Global.GFunc.SetItemsEnabled(oForm, false, "ETDOCNUM", "CBSERIES", "ETDOCDAT", "ETMERHN", "ETMERCNM", "ETSTYLDS", "ETSTYLCD", "ETDRFTNO");

            UpdateCADLoadButtonState(oForm);

            oForm.Items.Item("BTNSAVE").Enabled = false;
            oForm.Items.Item("BTNRFRSH").Enabled = false;
        }
        private static string MatrixText(SAPbouiCOM.Matrix matrix, string column, int row)
        {
            return ((SAPbouiCOM.EditText)matrix.Columns.Item(column).Cells.Item(row).Specific).Value.Trim();
        }

        private static bool IsAllCADColour(string code) { return code.Equals("ALLColour", StringComparison.OrdinalIgnoreCase) || code.Equals("ALL Colour", StringComparison.OrdinalIgnoreCase); }
        private static bool IsNoCADColour(string code) { return code.Equals("NoColour", StringComparison.OrdinalIgnoreCase); }
        private static bool IsMerchChecked(SAPbouiCOM.Matrix matrix, int row)
        {
            return ((SAPbouiCOM.CheckBox)matrix.Columns.Item("CLCLRAPL").Cells.Item(row).Specific).Checked;
        }

        private static readonly string[] CADFields ={
            "UseType","UseType Desc","Position",
            "ItemCode","Item Desc","UoM","Consumption",
            "Shrinkage","Wastage","Cut WD Inch","Cut WD CM",
            "Total Consumption","Remarks","BSCLR","MerchRef"
        };

        private static readonly string[] CADMatrixFields =
        {
    "CLUSETYP",
    "CLUSDESC",
    "CLPOSTN",
    "CLITMCOD",
    "CLITMNAM",
    "CLUOM",
    "CLCNSMPN",
    "CLSHRKPR",
    "CLWSTGP",
    "CLCTWDIN",
    "CLCTWDCM",
    "CLTTLCON",
    "CLRMRKS",
    "CLBSCLR",
    "CLMERREF"
};

        private static readonly string[] CADDbFields =
        {
    "U_USETYPE",
    "U_USETYPENM",
    "U_POSITION",
    "U_ITEMCODE",
    "U_ITEMNAME",
    "U_UOM",
    "U_ACTCONSM",
    "U_SHRNLPRC",
    "U_CUTWSTG",
    "U_CBLWDIN",
    "U_CBLWDCM",
    "U_TTLCONSM",
    "U_REMARKS",
    "U_BASECLR",
    "U_MERREF"

};
        private static List<string> ReadCADColours(SAPbouiCOM.Matrix matrix)
        {
            var result = new List<string>();
            for (int i = 1; i <= matrix.RowCount; i++)
            {
                string code = MatrixText(matrix, "CLCLRCOD", i);
                if (!string.IsNullOrWhiteSpace(code) && !result.Any(x => x.Equals(code, StringComparison.OrdinalIgnoreCase))) result.Add(code);
            }
            return result;
        }

        private static SAPbouiCOM.DataTable EnsureCADGridSchema(SAPbouiCOM.Form form)
        {
            SAPbouiCOM.DataTable dt =form.DataSources.DataTables.Item("DT_CADCN");

            if (dt.Columns.Count != CADFields.Length ||!Enumerable.Range(0, CADFields.Length).All(i => dt.Columns.Item(i).Name == CADFields[i]))
            {
                string query = @"
                                SELECT
                                    ""U_USETYPE"" AS ""UseType"",
                                    ""U_USETYPENM"" AS ""UseType Desc"",
                                    ""U_POSITION"" AS ""Position"",
                                    ""U_ITEMCODE"" AS ""ItemCode"",
                                    ""U_ITEMNAME"" AS ""Item Desc"",
                                    ""U_UOM"" AS ""UoM"",
                                    ""U_ACTCONSM"" AS ""Consumption"",
                                    ""U_SHRNLPRC"" AS ""Shrinkage"",
                                    ""U_CUTWSTG"" AS ""Wastage"",
                                    ""U_CBLWDIN"" AS ""Cut WD Inch"",
                                    ""U_CBLWDCM"" AS ""Cut WD CM"",
                                    ""U_TTLCONSM"" AS ""Total Consumption"",
                                    ""U_REMARKS"" AS ""Remarks"",
                                    ""U_BASECLR"" AS ""BSCLR"",
                                    ""U_MERREF"" AS ""MerchRef""
                                FROM ""@FIL_DR_CADFABCN""
                                WHERE 1 = 0";

                dt.ExecuteQuery(query);
            }

            return dt;
        }

        private static Dictionary<string, string> NewCADFromMerch(SAPbouiCOM.Matrix matrix,int i,string colour)
        {
            var row = CADFields.ToDictionary(x => x, x => "");

            row["UseType"] = MatrixText(matrix, "CLUSETYP", i);
            row["UseType Desc"] =MatrixText(matrix, "CLUSDESC", i);
            row["Position"] =MatrixText(matrix, "CLPOS", i);
            row["ItemCode"] = MatrixText(matrix, "CLITMCOD", i);
            row["Item Desc"] =MatrixText(matrix, "CLITMNAM", i);
            row["UoM"] =MatrixText(matrix, "CLUOM", i);
            row["Shrinkage"] =MatrixText(matrix, "CLSHRKPR", i);
            row["Cut WD Inch"] = MatrixText(matrix, "CLCTWDIN", i);
            row["Cut WD CM"] =MatrixText(matrix, "CLCTWDCM", i);
            row["Consumption"] = "0";
            row["Wastage"] = "0";
            row["Total Consumption"] = "0";
            row["BSCLR"] = colour;

            // Maintain reference to the original Merchandise row.
            row["MerchRef"] = MatrixText(matrix, "CLROWREF", i);

            return row;
        }

        private static bool SameCADKey(Dictionary<string, string> row, string colour, string useType, string itemCode, string position)
        {
            return row["BSCLR"].Equals(colour, StringComparison.OrdinalIgnoreCase) &&
                   row["UseType"].Equals(useType, StringComparison.OrdinalIgnoreCase) &&
                   row["ItemCode"].Equals(itemCode, StringComparison.OrdinalIgnoreCase) &&
                   row["Position"].Equals(position, StringComparison.OrdinalIgnoreCase);
        }

        private static bool SameCADReference(Dictionary<string, string> row,string colour,string merchRef)
        {
            if (string.IsNullOrWhiteSpace(merchRef))
                return false;

            if (!row.TryGetValue("MerchRef", out string savedRef))
                return false;

            if (string.IsNullOrWhiteSpace(savedRef))
                return false;

            return string.Equals(savedRef,merchRef, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(row["BSCLR"],colour,StringComparison.OrdinalIgnoreCase);
        }

        private static string GetCADRecordKey(Dictionary<string, string> row)
        {
            string merchRef = row["MerchRef"].Trim();
            string colour = row["BSCLR"].Trim();

            if (IsAllCADColour(colour))
                colour = "ALLColour";

            return merchRef + "|" + colour;
        }
        private static void ValidateCADRowsForSave(SAPbouiCOM.Form oForm, List<Dictionary<string, string>> gridRows, string activeScope)
        {
            if (gridRows.Count == 0)
                throw new InvalidOperationException("No CAD consumption records are loaded.");

            SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXMRCON").Specific;

            var expected = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var actual = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            bool isBulk = IsAllCADColour(activeScope);

            for (int i = 1; i <= merch.RowCount; i++)
            {
                string itemCode = MatrixText(merch, "CLITMCOD", i);

                if (string.IsNullOrWhiteSpace(itemCode))
                    continue;

                string merchRef = MatrixText(merch, "CLROWREF", i);

                if (string.IsNullOrWhiteSpace(merchRef))
                    throw new InvalidOperationException($"Missing Merchandise reference at row {i}.");

                if (!references.Add(merchRef))
                    throw new InvalidOperationException($"Duplicate Merchandise reference at row {i}.");

                bool colourApplicable = IsMerchChecked(merch, i);

                if (!isBulk && colourApplicable == IsNoCADColour(activeScope))
                    continue;

                string colour = isBulk ? (colourApplicable ? "ALLColour" : "NoColour") : activeScope;

                var record = NewCADFromMerch(merch, i, colour);
                expected.Add(GetCADRecordKey(record), record);
            }

            string[] merchandiseFields = { "UseType", "UseType Desc", "Position", "ItemCode", "Item Desc", "UoM" };
            string[] numericMerchandiseFields = { "Shrinkage", "Cut WD Inch", "Cut WD CM" };

            foreach (var row in gridRows)
            {
                if (string.IsNullOrWhiteSpace(row["MerchRef"]))
                    throw new InvalidOperationException($"Missing Merchandise reference for item {row["ItemCode"]}.");

                string key = GetCADRecordKey(row);

                if (!actual.Add(key))
                    throw new InvalidOperationException($"Duplicate CAD record for item {row["ItemCode"]} and colour {row["BSCLR"]}.");

                if (!expected.TryGetValue(key, out var source))
                    throw new InvalidOperationException("CAD data no longer matches Merchandise. Please review the Merchandise data.");

                foreach (string field in merchandiseFields)
                {
                    if (!string.Equals(row[field], source[field], StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException($"Merchandise {field} has changed for item {row["ItemCode"]}.");
                }

                foreach (string field in numericMerchandiseFields)
                {
                    if (!decimal.TryParse(row[field], out decimal gridValue))
                        throw new InvalidOperationException($"Invalid {field} for item {row["ItemCode"]}.");

                    decimal sourceValue = 0;

                    if (!string.IsNullOrWhiteSpace(source[field]) && !decimal.TryParse(source[field], out sourceValue))
                        throw new InvalidOperationException($"Invalid Merchandise {field} for item {row["ItemCode"]}.");

                    if (gridValue != sourceValue)
                        throw new InvalidOperationException($"Merchandise {field} has changed for item {row["ItemCode"]}.");
                }

                if (!decimal.TryParse(row["Consumption"], out decimal consumption) || consumption < 0)
                    throw new InvalidOperationException($"Invalid consumption for item {row["ItemCode"]}.");

                if (!decimal.TryParse(row["Wastage"], out decimal wastage) || wastage < 0)
                    throw new InvalidOperationException($"Invalid wastage for item {row["ItemCode"]}.");

                row["Total Consumption"] = (consumption + (consumption * wastage / 100)).ToString("0.######");
            }

            if (!actual.SetEquals(expected.Keys))
                throw new InvalidOperationException("CAD grid is incomplete or Merchandise items have changed. Please review the loaded data.");
        }

        private static List<Dictionary<string, string>> BuildBulkCADRecords(SAPbouiCOM.Form oForm, List<Dictionary<string, string>> gridRows)
        {
            SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)oForm.Items.Item("MTXCDCLR").Specific;

            var groups = ReadCADColours(colours);
            var physicalColours = groups.Where(x => !IsAllCADColour(x) && !IsNoCADColour(x)).ToList();

            if (physicalColours.Count == 0)
                throw new InvalidOperationException("Please load available CAD colours first.");

            var result = new List<Dictionary<string, string>>();

            var allColourRows = gridRows.Where(x => IsAllCADColour(x["BSCLR"])).ToList();
            var noColourRows = gridRows.Where(x => IsNoCADColour(x["BSCLR"])).ToList();

            if (noColourRows.Count > 0 && !groups.Any(IsNoCADColour))
                throw new InvalidOperationException("NoColour is missing. Please click Load Colour first.");

            // Generate individual physical colour records.
            foreach (string colour in physicalColours)
            {
                foreach (var row in allColourRows)
                {
                    var record = new Dictionary<string, string>(row);
                    record["BSCLR"] = colour;
                    result.Add(record);
                }
            }

            // Store common ALLColour reference records.
            foreach (var row in allColourRows)
            {
                var record = new Dictionary<string, string>(row);
                record["BSCLR"] = "ALLColour";
                result.Add(record);
            }

            // Store non-colour-applicable records only once.
            foreach (var row in noColourRows)
            {
                var record = new Dictionary<string, string>(row);
                record["BSCLR"] = "NoColour";
                result.Add(record);
            }

            return result;
        }
        private static List<Dictionary<string, string>> BuildIndividualCADRecords(List<Dictionary<string, string>> existing, List<Dictionary<string, string>> gridRows, string activeScope)
        {
            var result = existing.Where(x => !string.Equals(x["BSCLR"], activeScope, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var row in gridRows)
            {
                var record = new Dictionary<string, string>(row);
                record["BSCLR"] = activeScope;
                result.Add(record);
            }

            return result;
        }

        private static void ValidateStoredCADRecords(List<Dictionary<string, string>> records)
        {
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in records)
            {
                if (string.IsNullOrWhiteSpace(row["ItemCode"]))
                    throw new InvalidOperationException("Empty ItemCode found in CAD consumption.");

                if (string.IsNullOrWhiteSpace(row["MerchRef"]))
                    throw new InvalidOperationException($"Missing Merchandise reference for item {row["ItemCode"]}.");

                if (string.IsNullOrWhiteSpace(row["BSCLR"]))
                    throw new InvalidOperationException($"Missing colour for item {row["ItemCode"]}.");

                if (!keys.Add(GetCADRecordKey(row)))
                    throw new InvalidOperationException($"Duplicate CAD record found for item {row["ItemCode"]} and colour {row["BSCLR"]}.");
            }
        }

        private static List<Dictionary<string, string>> ReadStoredCAD(SAPbouiCOM.Form form)
        {
            SAPbouiCOM.DBDataSource db = form.DataSources.DBDataSources.Item("@FIL_DR_CADFABCN");
            var records = new List<Dictionary<string, string>>();
            for (int i = 0; i < db.Size; i++)
            {
                var record = new Dictionary<string, string>();
                for (int j = 0; j < CADFields.Length; j++) record[CADFields[j]] = db.GetValue(CADDbFields[j], i).Trim();
                if (!string.IsNullOrWhiteSpace(record["ItemCode"])) records.Add(record);
            }
            return records;
        }

        private static void WriteStoredCAD(SAPbouiCOM.Form form, List<Dictionary<string, string>> records)
        {
            SAPbouiCOM.Matrix matrix = (SAPbouiCOM.Matrix)form.Items.Item("MTXCDCON").Specific;
            SAPbouiCOM.DBDataSource db = form.DataSources.DBDataSources.Item("@FIL_DR_CADFABCN");
            db.Clear();
            for (int i = 0; i < records.Count; i++)
            {
                db.InsertRecord(i);
                db.SetValue("LineId", i, (i + 1).ToString());
                for (int j = 0; j < CADFields.Length; j++) db.SetValue(CADDbFields[j], i, records[i][CADFields[j]]);
            }
            matrix.LoadFromDataSource();
        }

        private static List<Dictionary<string, string>> ReadCADGrid(SAPbouiCOM.Form form)
        {
            SAPbouiCOM.Grid grid = (SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific;
            SAPbouiCOM.DataTable dt = grid.DataTable;
            var rows = new List<Dictionary<string, string>>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var row = new Dictionary<string, string>();
                foreach (string field in CADFields) row[field] = dt.GetValue(field, i).ToString().Trim();
                if (!string.IsNullOrWhiteSpace(row["ItemCode"])) rows.Add(row);
            }
            return rows;
        }

        private static void FillCADGrid(SAPbouiCOM.Form form, List<Dictionary<string, string>> rows, bool addBlankRow)
        {
            SAPbouiCOM.Grid grid = (SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific;
            SAPbouiCOM.DataTable dt = EnsureCADGridSchema(form);
            dt.Rows.Clear();
            foreach (var record in rows)
            {
                dt.Rows.Add(); int index = dt.Rows.Count - 1;
                foreach (string field in CADFields) dt.SetValue(field, index, record[field]);
            }
            if (addBlankRow)
            {
                // Blank rows only for a single colour. A multi-colour blank row cannot be assigned a safe BSCLR.
                string active = ((SAPbouiCOM.EditText)form.Items.Item("ETCDCLR").Specific).Value.Trim();
                if (!IsAllCADColour(active))
                {
                    dt.Rows.Add(); int index = dt.Rows.Count - 1;
                    foreach (string field in CADFields) dt.SetValue(field, index, field == "BSCLR" ? active : (field == "Consumption" || field == "Shrinkage" || field == "Wastage" || field == "Cut WD Inch" || field == "Cut WD CM" || field == "Total Consumption" ? "0" : ""));
                }
            }
            grid.DataTable = dt;
            grid.AutoResizeColumns();
        }

        private static string CADGridSignature(SAPbouiCOM.Form form)
        {
            var dt = ((SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific).DataTable;
            if (dt.Columns.Count != CADFields.Length) return "";
            var lines = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(dt.GetValue("ItemCode", i).ToString())) continue;
                lines.Add(string.Join("\u001f", CADFields.Select(f => dt.GetValue(f, i).ToString().Trim())));
            }
            return string.Join("\u001e", lines);
        }

        private static void RememberCADGrid(SAPbouiCOM.Form form) { _cadGridBaseline[form.UniqueID] = CADGridSignature(form); }
        private static bool CheckCADGridSaved(SAPbouiCOM.Form form)
        {
            if (_cadGridBaseline.TryGetValue(form.UniqueID, out string before) && before != CADGridSignature(form))
            {
                Global.GFunc.ShowError("Unsaved CAD grid changes found. Click SAVE before switching colours or updating the document.");
                return false;
            }
            return true;
        }

        private static bool ValidateCADColourConsistency(SAPbouiCOM.Form form)
        {
            SAPbouiCOM.Matrix merch =(SAPbouiCOM.Matrix)form.Items.Item("MTXMRCON").Specific;
            SAPbouiCOM.Matrix colours =(SAPbouiCOM.Matrix)form.Items.Item("MTXCDCLR").Specific;
            SAPbouiCOM.Matrix stored =(SAPbouiCOM.Matrix)form.Items.Item("MTXCDCON").Specific;

            merch.FlushToDataSource();
            stored.FlushToDataSource();

            var groups = ReadCADColours(colours);
            bool uncheckedItems = false;

            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Get allowed CAD colours.
            foreach (string group in groups)
            {
                if (!IsAllCADColour(group))
                    allowed.Add(group);
            }

            // Check whether any merchandise item is not colour applicable.
            for (int i = 1; i <= merch.RowCount; i++)
            {
                if (string.IsNullOrWhiteSpace(
                    MatrixText(merch, "CLITMCOD", i)))
                {
                    continue;
                }

                if (!IsMerchChecked(merch, i))
                {
                    uncheckedItems = true;
                    break;
                }
            }

            // Validation 07 & 08:
            // Validate NoColour applicability.
            if (uncheckedItems != allowed.Contains("NoColour"))
            {
                Global.GFunc.ShowError("Merchandise colour applicability has changed. " +
                    "Please click Load Colour before saving.");

                return false;
            }

            // Validation 09:
            // Validate stored CAD consumption colours.
            var saved = ReadStoredCAD(form);

            foreach (var row in saved)
            {
                // ALLColour is a stored reference, not a physical colour.
                if (IsAllCADColour(row["BSCLR"]))
                    continue;

                if (!allowed.Contains(row["BSCLR"]))
                {
                    Global.GFunc.ShowError("An outdated CAD consumption colour exists. Review CAD consumption before Update.");
                    return false;
                }
            }

            return true;
        }

        //private static bool ValidateCADColourConsistency(SAPbouiCOM.Form form)
        //{
        //    SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)form.Items.Item("MTXMRCON").Specific;
        //    SAPbouiCOM.Matrix colours = (SAPbouiCOM.Matrix)form.Items.Item("MTXCDCLR").Specific;
        //    SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)form.Items.Item("MTXCDCON").Specific;
        //    merch.FlushToDataSource(); stored.FlushToDataSource();
        //    var groups = ReadCADColours(colours);
        //    bool checkedItems = false, uncheckedItems = false;
        //    var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        //    foreach (string group in groups) if (!IsAllCADColour(group)) allowed.Add(group);
        //    for (int i = 1; i <= merch.RowCount; i++)
        //    {
        //        if (string.IsNullOrWhiteSpace(MatrixText(merch, "CLITMCOD", i))) continue;
        //        if (IsMerchChecked(merch, i)) checkedItems = true; else uncheckedItems = true;
        //    }
        //    //if ((checkedItems || uncheckedItems) && !groups.Any(IsAllCADColour)) { Global.GFunc.ShowError("Please click Load Colour before saving the document."); return false; }
        //    if (uncheckedItems != allowed.Contains("NoColour")) { Global.GFunc.ShowError("Merchandise colour applicability has changed. Please click Load Colour before saving."); return false; }
        //    var saved = ReadStoredCAD(form);
        //    foreach (var row in saved)
        //    {
        //        if (!allowed.Contains(row["BSCLR"])) { Global.GFunc.ShowError("An outdated CAD consumption colour exists. Review CAD consumption before Update."); return false; }
        //        //bool match = false;
        //        //for (int i = 1; i <= merch.RowCount; i++)
        //        //{
        //        //    if (MatrixText(merch, "CLITMCOD", i).Equals(row["ItemCode"], StringComparison.OrdinalIgnoreCase) && MatrixText(merch, "CLPOS", i).Equals(row["Position"], StringComparison.OrdinalIgnoreCase) && IsMerchChecked(merch, i) != IsNoCADColour(row["BSCLR"])) { match = true; break; }
        //        //}
        //        //if (!match) { Global.GFunc.ShowError("A CAD consumption item no longer matches Merchandise colour applicability. Reconcile the CAD details before Update."); return false; }
        //    }
        //    return true;
        //}

        // Invoked from Menu.cs MenuUID 1293 BEFORE action. Cancel the SAP default and delete synchronously.
        public static void DeleteCADSelectedRow(SAPbouiCOM.Form form)
        {
            if (!_cadDeleteContext.TryGetValue(form.UniqueID, out var info))
            {
                Global.GFunc.ShowError("Please right-click and select a CAD row to delete.");
                return;
            }

            _cadDeleteContext.Remove(form.UniqueID);

            if (form.Mode != SAPbouiCOM.BoFormMode.fm_ADD_MODE &&
                form.Mode != SAPbouiCOM.BoFormMode.fm_UPDATE_MODE &&
                form.Mode != SAPbouiCOM.BoFormMode.fm_OK_MODE)
            {
                Global.GFunc.ShowError("Row deletion is not allowed in this form mode.");
                return;
            }

            if (!CheckCADGridSaved(form)) return;

            bool frozen = false;

            try
            {
                form.Freeze(true);
                frozen = true;

                SAPbouiCOM.Matrix merch = (SAPbouiCOM.Matrix)form.Items.Item("MTXMRCON").Specific;
                SAPbouiCOM.Matrix stored = (SAPbouiCOM.Matrix)form.Items.Item("MTXCDCON").Specific;
                SAPbouiCOM.Grid grid = (SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific;

                stored.FlushToDataSource();
                var data = ReadStoredCAD(form);

                if (info.Item1 == "MTXMRCON")
                {
                    int rowIndex = info.Item2;

                    if (rowIndex < 1 || rowIndex > merch.RowCount)
                    {
                        Global.GFunc.ShowError("Please select a valid merchandise row.");
                        return;
                    }

                    string code = MatrixText(merch, "CLITMCOD", rowIndex);
                    string position = MatrixText(merch, "CLPOS", rowIndex);
                    string useType = MatrixText(merch, "CLUSETYP", rowIndex);

                    if (string.IsNullOrWhiteSpace(code)) return;

                    merch.FlushToDataSource();

                    SAPbouiCOM.DBDataSource db = form.DataSources.DBDataSources.Item("@FIL_DR_CADMFAB");

                    if (rowIndex - 1 >= db.Size)
                    {
                        Global.GFunc.ShowError("Invalid Merchandise Consumption datasource row.");
                        return;
                    }

                    db.RemoveRecord(rowIndex - 1);

                    for (int i = 0; i < db.Size; i++)
                        db.SetValue("LineId", i, (i + 1).ToString());

                    merch.LoadFromDataSource();

                    data.RemoveAll(x =>
                        x["ItemCode"].Equals(code, StringComparison.OrdinalIgnoreCase) &&
                        x["Position"].Equals(position, StringComparison.OrdinalIgnoreCase) &&
                        x["UseType"].Equals(useType, StringComparison.OrdinalIgnoreCase));

                    WriteStoredCAD(form, data);

                    RemoveCADGridRows(form, x =>
                        x["ItemCode"].Equals(code, StringComparison.OrdinalIgnoreCase) &&
                        x["Position"].Equals(position, StringComparison.OrdinalIgnoreCase) &&
                        x["UseType"].Equals(useType, StringComparison.OrdinalIgnoreCase));
                }
                else if (info.Item1 == "GRDCDCON")
                {
                    int selectedRow = info.Item2;

                    if (selectedRow < 0 || selectedRow >= grid.Rows.Count)
                    {
                        Global.GFunc.ShowError("Please select a valid CAD Consumption grid row.");
                        return;
                    }

                    int dtRow = grid.GetDataTableRowIndex(selectedRow);
                    SAPbouiCOM.DataTable dt = grid.DataTable;

                    if (dtRow < 0 || dtRow >= dt.Rows.Count)
                    {
                        Global.GFunc.ShowError("Invalid CAD Consumption datasource row.");
                        return;
                    }

                    string code = dt.GetValue("ItemCode", dtRow).ToString().Trim();
                    string position = dt.GetValue("Position", dtRow).ToString().Trim();
                    string colour = dt.GetValue("BSCLR", dtRow).ToString().Trim();
                    string useType = dt.GetValue("UseType", dtRow).ToString().Trim();

                    if (string.IsNullOrWhiteSpace(code))
                    {
                        Global.GFunc.ShowError("Cannot delete an empty CAD Consumption row.");
                        return;
                    }

                    int removedCount = data.RemoveAll(x =>
                        SameCADKey(x, colour, useType, code, position));

                    if (removedCount == 0)
                    {
                        Global.GFunc.ShowError("Matching CAD Consumption record was not found in the stored datasource.");
                        return;
                    }

                    // Update DBDataSource and refresh MTXCDCON.
                    WriteStoredCAD(form, data);

                    // Remove the selected record from GRDCDCON.
                    dt.Rows.Remove(dtRow);
                }
                else
                {
                    Global.GFunc.ShowError("Invalid CAD row selection.");
                    return;
                }

                RememberCADGrid(form);

                if (form.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                    form.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                Application.SBO_Application.StatusBar.SetText(
                    "CAD row deleted successfully. Click SAP Update/Add to save changes.",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError($"CAD Delete Row Error: {ex.Message}");
            }
            finally
            {
                if (frozen) form.Freeze(false);
            }
        }

        private static void RemoveCADGridRows(SAPbouiCOM.Form form, Func<Dictionary<string, string>, bool> remove)
        {
            SAPbouiCOM.DataTable dt = ((SAPbouiCOM.Grid)form.Items.Item("GRDCDCON").Specific).DataTable;

            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                var row = new Dictionary<string, string>();

                foreach (string field in CADFields)
                    row[field] = dt.GetValue(field, i).ToString().Trim();

                if (remove(row))
                    dt.Rows.Remove(i);
            }
        }


        //___________________________________________________________________Form Resize_______________________________________________________

        //___________________________________________Form Resize___________________________________________

        private void Form_ResizeAfter(SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = null;
            bool frozen = false;

            try
            {
                oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);

                oForm.Freeze(true);
                frozen = true;

                int formWidth = oForm.ClientWidth;
                int formHeight = oForm.ClientHeight;

                int gap = 10;
                int margin = 10;

                //________________________________ Header Grids __________________________________

                SAPbouiCOM.Item grdClr = oForm.Items.Item("GRDSCLR");
                SAPbouiCOM.Item grdSize = oForm.Items.Item("GRDSIZE");
                SAPbouiCOM.Item etStntry = oForm.Items.Item("ETSTNTRY");
                SAPbouiCOM.Item stDocDate = oForm.Items.Item("STDOCDAT");

                grdClr.Top = 31;
                grdClr.Left = etStntry.Left + etStntry.Width + 35;
                grdClr.Width = 180;
                grdClr.Height = 122;

                grdSize.Top = 28;
                grdSize.Left = grdClr.Left + grdClr.Width + 35;
                grdSize.Width = Math.Max(120, stDocDate.Left - grdSize.Left - 45);
                grdSize.Height = 134;


                //________________________________ Header Status __________________________________

                SAPbouiCOM.Item stMerStatus = oForm.Items.Item("STMERSTS");
                SAPbouiCOM.Item stCadStatus = oForm.Items.Item("STCADSTS");

                stMerStatus.Left = stDocDate.Left + 5;
                stMerStatus.Top = 90;
                stMerStatus.Width = Math.Max(
                    120,
                    formWidth - stMerStatus.Left - 20
                );
                stMerStatus.Height = 14;

                stCadStatus.Left = stMerStatus.Left;
                stCadStatus.Top = stMerStatus.Top + 18;
                stCadStatus.Width = stMerStatus.Width;
                stCadStatus.Height = 14;


                //________________________________ Footer Controls __________________________________

                SAPbouiCOM.Item btnAdd = oForm.Items.Item("1");
                SAPbouiCOM.Item btnCancel = oForm.Items.Item("2");

                SAPbouiCOM.Item remarksLabel = oForm.Items.Item("STREMRKS");
                SAPbouiCOM.Item remarksEdit = oForm.Items.Item("ETREMRKS");

                int footerHeight = Math.Max(btnAdd.Height, remarksEdit.Height);
                int footerTop = formHeight - footerHeight - 12;


                //________________________________ Tab Container __________________________________

                SAPbouiCOM.Item tab = oForm.Items.Item("Item_8");

                tab.Width = Math.Max(760, formWidth - tab.Left - 12);
                tab.Height = Math.Max(190, footerTop - tab.Top - 8);


                //________________________________ Folder Captions __________________________________

                SAPbouiCOM.Item folderMer = oForm.Items.Item("FOLMERCON");
                SAPbouiCOM.Item folderCad = oForm.Items.Item("FOLCANCN");
                SAPbouiCOM.Item folderTemp = oForm.Items.Item("FOLTEMP");

                folderMer.Width = 210;
                folderCad.Width = 165;
                folderTemp.Width = 80;


                //________________________________ Common Content Area __________________________________

                int contentTop = tab.Top + 20;
                int contentBottom = tab.Top + tab.Height - 12;

                int contentHeight = Math.Max(
                    70,
                    contentBottom - contentTop
                );


                //________________________________ Merchandise Consumption __________________________________

                SAPbouiCOM.Item mtxMrCon = oForm.Items.Item("MTXMRCON");

                mtxMrCon.Top = contentTop;
                mtxMrCon.Left = tab.Left + 15;

                mtxMrCon.Width = Math.Max(
                    300,
                    tab.Width - 30
                );

                mtxMrCon.Height = contentHeight;


                //________________________________ CAD Consumption Controls __________________________________

                SAPbouiCOM.Item mtxCdClr = oForm.Items.Item("MTXCDCLR");

                SAPbouiCOM.Item stCdClr = oForm.Items.Item("STCDCLR");
                SAPbouiCOM.Item etCdClr = oForm.Items.Item("ETCDCLR");

                SAPbouiCOM.Item grdCdCon = oForm.Items.Item("GRDCDCON");
                SAPbouiCOM.Item chkAllClr = oForm.Items.Item("CHKALCLR");

                SAPbouiCOM.Item btnLoadClr = oForm.Items.Item("BTNLDCLR");
                SAPbouiCOM.Item btnLoadCad = oForm.Items.Item("BTNLDCAD");
                SAPbouiCOM.Item btnRefresh = oForm.Items.Item("BTNRFRSH");
                SAPbouiCOM.Item btnSave = oForm.Items.Item("BTNSAVE");

                int leftMatrixWidth = 210;

                int labelTop = contentTop;
                int gridTop = labelTop + 24;

                int actionButtonHeight = 15;

                int buttonTop = contentBottom - actionButtonHeight;

                int gridHeight = Math.Max(
                    65,
                    buttonTop - gridTop - 8
                );


                //________________________________ CAD Colour Matrix __________________________________

                mtxCdClr.Top = labelTop;
                mtxCdClr.Left = tab.Left + 10;

                mtxCdClr.Width = leftMatrixWidth;
                mtxCdClr.Height = Math.Max(
                    65,
                    buttonTop - labelTop - 8
                );


                //________________________________ Selected Colour __________________________________

                stCdClr.Top = labelTop;
                stCdClr.Left = mtxCdClr.Left + mtxCdClr.Width + gap;
                stCdClr.Width = 90;

                etCdClr.Top = labelTop;
                etCdClr.Left = stCdClr.Left + stCdClr.Width + 5;
                etCdClr.Width = 80;


                //________________________________ Applicable For All Colour __________________________________

                chkAllClr.Top = labelTop;
                chkAllClr.Left = etCdClr.Left + etCdClr.Width + gap;

                chkAllClr.Width = 166;
                chkAllClr.Height = etCdClr.Height;


                //________________________________ Load CAD Button __________________________________

                btnLoadCad.Width = 65;
                btnLoadCad.Height = actionButtonHeight;

                btnLoadCad.Top = labelTop;

                btnLoadCad.Left =
                    chkAllClr.Left + chkAllClr.Width + gap;


                //________________________________ CAD Consumption Grid __________________________________

                grdCdCon.Top = gridTop;

                grdCdCon.Left =
                    mtxCdClr.Left + mtxCdClr.Width + gap;

                grdCdCon.Width = Math.Max(
                    140,
                    tab.Left + tab.Width - grdCdCon.Left - 15
                );

                grdCdCon.Height = gridHeight;


                //________________________________ Load Colour Button __________________________________

                btnLoadClr.Width = 85;
                btnLoadClr.Height = actionButtonHeight;

                btnLoadClr.Top = buttonTop;
                btnLoadClr.Left = mtxCdClr.Left;


                //________________________________ Save Button __________________________________

                btnSave.Width = 65;
                btnSave.Height = actionButtonHeight;

                btnSave.Top = buttonTop;

                btnSave.Left =
                    tab.Left + tab.Width - 15 - btnSave.Width;


                //________________________________ Refresh Button __________________________________

                btnRefresh.Width = 65;
                btnRefresh.Height = actionButtonHeight;

                btnRefresh.Top = buttonTop;

                btnRefresh.Left =
                    btnSave.Left - 3 - btnRefresh.Width;


                //________________________________ Temporary Matrix __________________________________

                SAPbouiCOM.Item mtxCdCon = oForm.Items.Item("MTXCDCON");

                mtxCdCon.Top = contentTop;
                mtxCdCon.Left = tab.Left + 15;

                mtxCdCon.Width = Math.Max(
                    300,
                    tab.Width - 30
                );

                mtxCdCon.Height = contentHeight;


                //________________________________ Bottom Add / Cancel __________________________________

                btnAdd.Left = 13;
                btnCancel.Left = btnAdd.Left + btnAdd.Width + 3;

                btnAdd.Top =
                    footerTop + (footerHeight - btnAdd.Height) / 2;

                btnCancel.Top =
                    footerTop + (footerHeight - btnCancel.Height) / 2;


                //________________________________ Remarks Footer __________________________________

                remarksLabel.Left =
                    btnCancel.Left + btnCancel.Width + 90;

                remarksEdit.Left =
                    remarksLabel.Left + remarksLabel.Width + 8;

                remarksEdit.Width = Math.Max(
                    160,
                    Math.Min(
                        407,
                        tab.Left + tab.Width - remarksEdit.Left - 20
                    )
                );

                remarksEdit.Top =
                    footerTop + (footerHeight - remarksEdit.Height) / 2;

                remarksLabel.Top =
                    footerTop + (footerHeight - remarksLabel.Height) / 2;


                //________________________________ Resize Matrix / Grid Columns __________________________________

                AutoResizeAllMatrixAndGridColumns(oForm);
            }
            catch (Exception ex)
            {
                Global.GFunc.ShowError(
                    $"CAD Form Resize Error: {ex.Message}"
                );
            }
            finally
            {
                if (frozen && oForm != null)
                {
                    oForm.Freeze(false);
                }
            }
        }



        //___________________________________________________________________Form Resize_______________________________________________________
        //private void Form_ResizeAfter(SAPbouiCOM.SBOItemEventArg pVal)
        //{
        //    SAPbouiCOM.Form oForm = null;
        //    bool frozen = false;

        //    try
        //    {
        //        oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
        //        oForm.Freeze(true);
        //        frozen = true;

        //        int formHeight = oForm.ClientHeight;
        //        int gap = 10;

        //        // Header Colour and Size Grids
        //        SAPbouiCOM.Item grdClr = oForm.Items.Item("GRDSCLR");
        //        SAPbouiCOM.Item grdSize = oForm.Items.Item("GRDSIZE");
        //        SAPbouiCOM.Item etStntry = oForm.Items.Item("ETSTNTRY");
        //        SAPbouiCOM.Item stDocDate = oForm.Items.Item("STDOCDAT");

        //        grdClr.Top = 31;
        //        grdClr.Left = etStntry.Left + etStntry.Width + 35;
        //        grdClr.Width = 235;
        //        grdClr.Height = 122;

        //        grdSize.Top = 28;
        //        grdSize.Left = grdClr.Left + grdClr.Width + 20;
        //        grdSize.Width = Math.Max(120, stDocDate.Left - grdSize.Left - 15);
        //        grdSize.Height = 130;

        //        // Footer Controls
        //        SAPbouiCOM.Item btnAdd = oForm.Items.Item("1");
        //        SAPbouiCOM.Item btnCancel = oForm.Items.Item("2");
        //        SAPbouiCOM.Item remarksLabel = oForm.Items.Item("STREMRKS");
        //        SAPbouiCOM.Item remarksEdit = oForm.Items.Item("ETREMRKS");

        //        int footerHeight = Math.Max(btnAdd.Height, remarksEdit.Height);
        //        int footerTop = formHeight - footerHeight - 12;

        //        // Tab Container
        //        SAPbouiCOM.Item tab = oForm.Items.Item("Item_8");

        //        tab.Width = Math.Max(760, oForm.Width - 38);
        //        tab.Height = Math.Max(190, footerTop - tab.Top - 8);

        //        // Folder Captions
        //        SAPbouiCOM.Item folderMer = oForm.Items.Item("FOLMERCON");
        //        SAPbouiCOM.Item folderCad = oForm.Items.Item("FOLCANCN");

        //        folderMer.Width = 210;
        //        folderCad.Width = 165;

        //        // Common Content Area
        //        int contentTop = tab.Top + 20;
        //        int contentBottom = tab.Top + tab.Height - 12;
        //        int contentHeight = Math.Max(70, contentBottom - contentTop);

        //        // Merchandise Consumption Matrix
        //        SAPbouiCOM.Item mtxMrCon = oForm.Items.Item("MTXMRCON");

        //        mtxMrCon.Top = contentTop;
        //        mtxMrCon.Left = tab.Left + 15;
        //        mtxMrCon.Width = Math.Max(300, tab.Width - 30);
        //        mtxMrCon.Height = contentHeight;

        //        // CAD Consumption Controls
        //        SAPbouiCOM.Item mtxCdClr = oForm.Items.Item("MTXCDCLR");
        //        SAPbouiCOM.Item stCdClr = oForm.Items.Item("STCDCLR");
        //        SAPbouiCOM.Item etCdClr = oForm.Items.Item("ETCDCLR");
        //        SAPbouiCOM.Item grdCdCon = oForm.Items.Item("GRDCDCON");
        //        SAPbouiCOM.Item chkAllClr = oForm.Items.Item("CHKALCLR");

        //        SAPbouiCOM.Item btnLoadClr = oForm.Items.Item("BTNLDCLR");
        //        SAPbouiCOM.Item btnLoadCad = oForm.Items.Item("BTNLDCAD");
        //        SAPbouiCOM.Item btnSave = oForm.Items.Item("BTNSAVE");

        //        int leftMatrixWidth = 310;
        //        int labelTop = contentTop;
        //        int gridTop = labelTop + 24;
        //        int gridHeight = Math.Max(65, contentBottom - gridTop - 30);

        //        // CAD Colour Matrix
        //        mtxCdClr.Top = labelTop;
        //        mtxCdClr.Left = tab.Left + 10;
        //        mtxCdClr.Width = leftMatrixWidth;
        //        mtxCdClr.Height = gridHeight + 10;

        //        // CAD Consumption Grid
        //        grdCdCon.Top = gridTop;
        //        grdCdCon.Left = mtxCdClr.Left + mtxCdClr.Width + gap;
        //        grdCdCon.Width = Math.Max(
        //            140,
        //            tab.Left + tab.Width - grdCdCon.Left - 15
        //        );
        //        grdCdCon.Height = gridHeight;

        //        // Selected Colour Label
        //        stCdClr.Top = labelTop;
        //        stCdClr.Left = grdCdCon.Left;
        //        stCdClr.Width = 105;

        //        // Selected Colour EditText
        //        etCdClr.Top = labelTop;
        //        etCdClr.Left = stCdClr.Left + stCdClr.Width + 5;
        //        etCdClr.Width = 110;

        //        // Applicable For ALL Colour Checkbox
        //        chkAllClr.Top = etCdClr.Top;
        //        chkAllClr.Left = etCdClr.Left + etCdClr.Width + gap;
        //        chkAllClr.Width = 166;
        //        chkAllClr.Height = etCdClr.Height;

        //        // CAD Action Button Dimensions
        //        btnLoadClr.Width = 90;
        //        btnLoadCad.Width = 75;
        //        btnSave.Width = 65;

        //        // Common Button Height
        //        btnLoadClr.Height = btnSave.Height;
        //        btnLoadCad.Height = btnSave.Height;

        //        // CAD Action Buttons - Vertical Alignment
        //        btnSave.Top = contentBottom - btnSave.Height;
        //        btnLoadCad.Top = btnSave.Top;
        //        btnLoadClr.Top = btnSave.Top;

        //        // CAD Action Buttons - Horizontal Alignment
        //        // Right to Left: SAVE -> LOAD CAD -> Load Colour
        //        btnSave.Left = tab.Left + tab.Width - 15 - btnSave.Width;

        //        btnLoadCad.Left = btnSave.Left - gap - btnLoadCad.Width;

        //        btnLoadClr.Left = btnLoadCad.Left - gap - btnLoadClr.Width;

        //        // Temporary Matrix
        //        SAPbouiCOM.Item mtxCdCon = oForm.Items.Item("MTXCDCON");

        //        mtxCdCon.Top = contentTop;
        //        mtxCdCon.Left = tab.Left + 15;
        //        mtxCdCon.Width = Math.Max(300, tab.Width - 30);
        //        mtxCdCon.Height = contentHeight;

        //        // Bottom Add / Cancel Buttons
        //        btnAdd.Left = 13;
        //        btnCancel.Left = btnAdd.Left + btnAdd.Width + 3;

        //        btnAdd.Top = footerTop + (footerHeight - btnAdd.Height) / 2;
        //        btnCancel.Top = footerTop + (footerHeight - btnCancel.Height) / 2;

        //        // Remarks Footer Controls
        //        remarksLabel.Left = btnCancel.Left + btnCancel.Width + 90;
        //        remarksEdit.Left = remarksLabel.Left + remarksLabel.Width + 8;

        //        remarksEdit.Width = Math.Max(
        //            160,
        //            Math.Min(407, tab.Left + tab.Width - remarksEdit.Left - 20)
        //        );

        //        remarksEdit.Top = footerTop + (footerHeight - remarksEdit.Height) / 2;

        //        remarksLabel.Top = footerTop + (footerHeight - remarksLabel.Height) / 2;

        //        // Auto Resize Matrix and Grid Columns
        //        AutoResizeAllMatrixAndGridColumns(oForm);
        //    }
        //    catch (Exception ex)
        //    {
        //        Global.GFunc.ShowError($"CAD Form Resize Error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        if (frozen && oForm != null)
        //            oForm.Freeze(false);
        //    }
        //}






    }
}
