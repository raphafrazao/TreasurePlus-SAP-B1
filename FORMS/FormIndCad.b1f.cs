using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TreasurePlus
{
    [FormAttribute("Treasure", "FORMS/FormIndCad.b1f")]
    class FormIndCad : UserFormBase
    {
        public FormIndCad()
        {
        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        /// 
        private SAPbouiCOM.StaticText StaticText1;
        private SAPbouiCOM.StaticText StaticText2;
        private SAPbouiCOM.StaticText StaticText3;
        private SAPbouiCOM.StaticText StaticText4;
        private SAPbouiCOM.StaticText StaticText5;
        private SAPbouiCOM.Button Button0;
        private SAPbouiCOM.Button Button1;
        private SAPbouiCOM.EditText EditText6;
        private SAPbouiCOM.EditText EditText7;
        private SAPbouiCOM.ComboBox ComboBox0;
        private SAPbouiCOM.ComboBox ComboBox1;
        private SAPbouiCOM.EditText EditText10;
        private SAPbouiCOM.CheckBox CheckBox0;
        private SAPbouiCOM.EditText EditText11;
        private SAPbouiCOM.StaticText StaticText6;
        private SAPbouiCOM.StaticText StaticText0;
        private SAPbouiCOM.EditText EditText12;
        public override void OnInitializeComponent()
        {
            this.EditText12 = ((SAPbouiCOM.EditText)(this.GetItem("txtObs").Specific));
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
            // Obtém a referência ao formulário atual
            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)UIAPIRawForm;

            // Centraliza horizontalmente e verticalmente na área de trabalho do SAP
            oForm.Left = (SAPbouiCOM.Framework.Application.SBO_Application.Desktop.Width - oForm.Width) / 2;
            oForm.Top = (SAPbouiCOM.Framework.Application.SBO_Application.Desktop.Height - oForm.Height) / 2;
        }


    }
}
