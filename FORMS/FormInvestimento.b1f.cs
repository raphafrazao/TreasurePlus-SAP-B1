using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TreasurePlus
{
    [FormAttribute("TreasurePlus.FormInvestimento", "FORMS/FormInvestimento.b1f")]
    class FormInvestimento : UserFormBase
    {
        public FormInvestimento()
        {
        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.EditText25 = ((SAPbouiCOM.EditText)(this.GetItem("txtFilial").Specific));
            this.EditText25.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText25_ChooseFromListAfter);

            this.EditText26 = ((SAPbouiCOM.EditText)(this.GetItem("txtCodePN").Specific));
            this.EditText26.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText26_ChooseFromListAfter);

            this.EditText32 = ((SAPbouiCOM.EditText)(this.GetItem("txtNomePN").Specific));
            this.EditText32.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText32_ChooseFromListAfter);

            this.EditText27 = ((SAPbouiCOM.EditText)(this.GetItem("txtCtaInv").Specific));
            this.EditText27.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText27_ChooseFromListAfter);

            this.EditText28 = ((SAPbouiCOM.EditText)(this.GetItem("txtCtaBco").Specific));
            this.EditText28.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText28_ChooseFromListAfter);

            this.EditText29 = ((SAPbouiCOM.EditText)(this.GetItem("txtCtaRnd").Specific));
            this.EditText29.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText29_ChooseFromListAfter);

            this.EditText30 = ((SAPbouiCOM.EditText)(this.GetItem("txtCtaIR").Specific));
            this.EditText30.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText30_ChooseFromListAfter);

            this.EditText31 = ((SAPbouiCOM.EditText)(this.GetItem("U_IRAcc").Specific));
            this.EditText31.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText31_ChooseFromListAfter);

            this.OnCustomInitialize();
        }
        private SAPbouiCOM.EditText EditText0;
        private SAPbouiCOM.StaticText StaticText1;
        private SAPbouiCOM.EditText EditText2;
        private SAPbouiCOM.StaticText StaticText2;
        private SAPbouiCOM.EditText EditText3;
        private SAPbouiCOM.EditText EditText1;
        private SAPbouiCOM.EditText EditText4;
        private SAPbouiCOM.ComboBox ComboBox0;
        private SAPbouiCOM.StaticText StaticText3;
        private SAPbouiCOM.EditText EditText5;
        private SAPbouiCOM.EditText EditText6;
        private SAPbouiCOM.StaticText StaticText5;
        private SAPbouiCOM.EditText EditText7;
        private SAPbouiCOM.StaticText StaticText6;
        private SAPbouiCOM.EditText EditText8;
        private SAPbouiCOM.StaticText StaticText7;
        private SAPbouiCOM.EditText EditText9;
        private SAPbouiCOM.StaticText StaticText9;
        private SAPbouiCOM.EditText EditText10;
        private SAPbouiCOM.ComboBox ComboBox1;
        private SAPbouiCOM.StaticText StaticText10;
        private SAPbouiCOM.EditText EditText12;
        private SAPbouiCOM.StaticText StaticText11;
        private SAPbouiCOM.EditText EditText14;
        private SAPbouiCOM.StaticText StaticText12;
        private SAPbouiCOM.EditText EditText15;
        private SAPbouiCOM.StaticText StaticText13;
        private SAPbouiCOM.EditText EditText17;
        private SAPbouiCOM.StaticText StaticText14;
        private SAPbouiCOM.EditText EditText19;
        private SAPbouiCOM.Button Button0;
        private SAPbouiCOM.Button Button1;
        private SAPbouiCOM.EditText EditText20;
        private SAPbouiCOM.EditText EditText21;
        private SAPbouiCOM.EditText EditText22;
        private SAPbouiCOM.EditText EditText23;
        private SAPbouiCOM.EditText EditText24;
        private SAPbouiCOM.StaticText StaticText0;
        private SAPbouiCOM.EditText EditText25;



        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>
        public override void OnInitializeFormEvents()
        {

        }



        private void OnCustomInitialize()
        {
            this.UIAPIRawForm.Mode = SAPbouiCOM.BoFormMode.fm_ADD_MODE;

            // Aplica o filtro de Fornecedores (CardType = 'S') nas duas CFLs de PN
            AplicarFiltroCFL("CFL_CdPN", "CardType", "S");
            AplicarFiltroCFL("CFL_PN", "CardType", "S");
            AplicarFiltroCFL("CFL_INV", "Postable", "Y");
            AplicarFiltroCFL("CFL_BCO", "Postable", "Y");
            AplicarFiltroCFL("CFL_RND", "Postable", "Y");
            AplicarFiltroCFL("CFL_IR", "Postable", "Y");
            AplicarFiltroCFL("CFL_IOF", "Postable", "Y");
        }

        private void AplicarFiltroCFL(string cflUID, string alias, string valor)
        {
            try
            {
                SAPbouiCOM.ChooseFromList oCFL = this.UIAPIRawForm.ChooseFromLists.Item(cflUID);
                SAPbouiCOM.Conditions oCons = oCFL.GetConditions();
                SAPbouiCOM.Condition oCon = oCons.Add();

                oCon.Alias = alias;
                oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                oCon.CondVal = valor;

                oCFL.SetConditions(oCons);
            }
            catch (Exception ex)
            {
                Application.SBO_Application.StatusBar.SetText(
                    $"Erro ao filtrar CFL ({cflUID}): {ex.Message}",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }



        // =========================================================
        // 1. FILIAL (CFL_Filial -> Objeto 247 / OBPL)
        // =========================================================
        private void EditText25_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            var oCFLEvento = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            var oDataTable = oCFLEvento.SelectedObjects;

            if (oDataTable == null) return;

            string bplId = oDataTable.GetValue("BPLId", 0).ToString();
            string bplName = oDataTable.GetValue("BPLName", 0).ToString();

            // Grava o ID na tabela do UDO (@TP_INV) e o Nome no UserDataSource (udsFilial)
            this.UIAPIRawForm.DataSources.DBDataSources.Item("@TP_INV").SetValue("U_BPLId", 0, bplId);
            this.UIAPIRawForm.DataSources.UserDataSources.Item("udsFilial").ValueEx = bplName;
        }

        private SAPbouiCOM.EditText EditText26;

        // =========================================================
        // 2. PARCEIRO DE NEGÓCIOS (CFL_PN -> Objeto 2 / OCRD)
        // =========================================================
        private void PreencherPNCFL(SAPbouiCOM.SBOItemEventArg pVal)
        {
            var oCFLEvento = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            var oDataTable = oCFLEvento.SelectedObjects;

            if (oDataTable == null) return;

            string cardCode = oDataTable.GetValue("CardCode", 0).ToString();
            string cardName = oDataTable.GetValue("CardName", 0).ToString();

            // Grava o código na tabela do UDO (@TP_INV)
            this.UIAPIRawForm.DataSources.DBDataSources.Item("@TP_INV").SetValue("U_CreditorNumber", 0, cardCode);

            // Grava o nome no UserDataSource do PN (confirme se o nome exato no seu .b1f é "udNomePN")
            this.UIAPIRawForm.DataSources.UserDataSources.Item("udNomePN").ValueEx = cardName;
        }


        private void EditText26_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Campo txtCodePN
            PreencherPNCFL(pVal);

        }

        private SAPbouiCOM.EditText EditText27;
        // =========================================================
        // 3. MÉTODO GENÉRICO PARA AS 5 CONTAS CONTÁBEIS (OACT)
        // =========================================================
        private void PreencherContaCFL(SAPbouiCOM.SBOItemEventArg pVal, string campoTabela, string userDataSource)
        {
            var oCFLEvento = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            var oDataTable = oCFLEvento.SelectedObjects;

            if (oDataTable == null) return;

            string acctCode = oDataTable.GetValue("AcctCode", 0).ToString();
            string acctName = oDataTable.GetValue("AcctName", 0).ToString();

            // Grava o código na tabela @TP_INV e o nome no UserDataSource
            this.UIAPIRawForm.DataSources.DBDataSources.Item("@TP_INV").SetValue(campoTabela, 0, acctCode);
            this.UIAPIRawForm.DataSources.UserDataSources.Item(userDataSource).ValueEx = acctName;
        }


        private void EditText27_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Conta do Investimento
            PreencherContaCFL(pVal, "U_InvAcc", "uccInv");

        }

        private SAPbouiCOM.EditText EditText28;


        private void EditText28_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Conta Bancária de Contrapartida
            PreencherContaCFL(pVal, "U_BankAcc", "uccCP");

        }

        private SAPbouiCOM.EditText EditText29;

        private void EditText29_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Conta de Rendimentos
            PreencherContaCFL(pVal, "U_YieldAcc", "uccRend");

        }

        private SAPbouiCOM.EditText EditText30;

        private void EditText30_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Conta de IR
            PreencherContaCFL(pVal, "U_IRAcc", "uccIR");

        }

        private SAPbouiCOM.EditText EditText31;

        private void EditText31_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Conta de IOF
            PreencherContaCFL(pVal, "U_IOFAcc", "uccIOF");

        }

        private SAPbouiCOM.EditText EditText32;

        private void EditText32_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Campo txtNomePN
            PreencherPNCFL(pVal);

        }

        private SAPbouiCOM.EditText EditText11;
        private SAPbouiCOM.EditText EditText13;

        private void EditText13_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Conta de IOF
            PreencherContaCFL(pVal, "U_IOFAcc", "uccIOF");

        }
    }
}
