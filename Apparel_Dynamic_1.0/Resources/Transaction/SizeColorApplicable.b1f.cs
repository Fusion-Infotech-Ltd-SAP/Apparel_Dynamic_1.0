using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
        private SAPbouiCOM.StaticText STITMCOD;
        private SAPbouiCOM.EditText ETITMCOD;
        private SAPbouiCOM.Grid GRDSCLSZ;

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

      
    }
}
