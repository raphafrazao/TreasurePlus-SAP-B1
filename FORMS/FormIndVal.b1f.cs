using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;

namespace TreasurePlus
{
    [FormAttribute("TreasurePlus.FormIndVal", "FORMS/FormIndVal.b1f")]
    class FormIndVal : UserFormBase
    {
        public FormIndVal()
        {
        }

        private List<int> _linhasExcluidas = new List<int>();
        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_0").Specific));
            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_1").Specific));
            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_4").Specific));
            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("btnCarrega").Specific));
            this.Button0.ClickAfter += new SAPbouiCOM._IButtonEvents_ClickAfterEventHandler(this.Button0_ClickAfter);
            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("txtIdxCode").Specific));
            this.EditText1.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText1_ChooseFromListAfter);
            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("txtIdxNome").Specific));
            this.EditText4 = ((SAPbouiCOM.EditText)(this.GetItem("txtPeriod").Specific));
            this.EditText5 = ((SAPbouiCOM.EditText)(this.GetItem("txtAno").Specific));
            this.EditText6 = ((SAPbouiCOM.EditText)(this.GetItem("txtMes").Specific));
            this.StaticText5 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_13").Specific));
            this.Button1 = ((SAPbouiCOM.Button)(this.GetItem("btnAddLinh").Specific));
            this.Button1.ClickAfter += new SAPbouiCOM._IButtonEvents_ClickAfterEventHandler(this.Button1_ClickAfter);
            this.Button2 = ((SAPbouiCOM.Button)(this.GetItem("btnDelLinh").Specific));
            this.Button2.ClickAfter += new SAPbouiCOM._IButtonEvents_ClickAfterEventHandler(this.Button2_ClickAfter);
            this.Button3 = ((SAPbouiCOM.Button)(this.GetItem("btnGravar").Specific));
            this.Button3.ClickAfter += new SAPbouiCOM._IButtonEvents_ClickAfterEventHandler(this.Button3_ClickAfter);
           
            this.Matrix0 = ((SAPbouiCOM.Matrix)(this.GetItem("mtxValores").Specific));
            this.Matrix0.ValidateAfter += new SAPbouiCOM._IMatrixEvents_ValidateAfterEventHandler(this.Matrix0_ValidateAfter);
            this.OnCustomInitialize();

        }

        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>
        public override void OnInitializeFormEvents()
        {
            this.CloseAfter += new CloseAfterHandler(this.Form_CloseAfter);
        }

        private void OnCustomInitialize()
        {
            // Obtém a referência ao formulário atual
            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)UIAPIRawForm;

            // Centraliza horizontalmente e verticalmente na área de trabalho do SAP
            oForm.Left = (SAPbouiCOM.Framework.Application.SBO_Application.Desktop.Width - oForm.Width) / 2;
            oForm.Top = (SAPbouiCOM.Framework.Application.SBO_Application.Desktop.Height - oForm.Height) / 2;

            // Escuta os cliques na barra superior do SAP (Procurar / Adicionar)
            SAPbouiCOM.Framework.Application.SBO_Application.MenuEvent += SBO_Application_MenuEvent;

        }
        private void Form_CloseAfter(SAPbouiCOM.SBOItemEventArg pVal)
        {
            // Desconecta o evento ao fechar a tela
            SAPbouiCOM.Framework.Application.SBO_Application.MenuEvent -= SBO_Application_MenuEvent;
        }


        private SAPbouiCOM.StaticText StaticText0;
        private SAPbouiCOM.StaticText StaticText1;
        private SAPbouiCOM.StaticText StaticText2;
        private SAPbouiCOM.StaticText StaticText3;
        private SAPbouiCOM.Button Button0;
        private SAPbouiCOM.EditText EditText1;
        private SAPbouiCOM.EditText EditText3;
        private SAPbouiCOM.EditText EditText4;
        private SAPbouiCOM.EditText EditText5;
        private SAPbouiCOM.EditText EditText6;
        private SAPbouiCOM.StaticText StaticText5;
        private SAPbouiCOM.Button Button1;
        private SAPbouiCOM.Button Button2;
        private SAPbouiCOM.Button Button3;
        private SAPbouiCOM.Matrix Matrix0;

        private void EditText1_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.ISBOChooseFromListEventArg oCFLEvento = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable oDataTable = oCFLEvento.SelectedObjects;

            if (oDataTable != null && oDataTable.Rows.Count > 0)
            {
                string nome = Convert.ToString(oDataTable.GetValue("Name", 0));
                string period = Convert.ToString(oDataTable.GetValue("U_Periodicidade", 0));
                string code = Convert.ToString(oDataTable.GetValue("Code", 0));

                this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Nome").Value = nome;
                this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Code").Value = code;
                this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Period").Value = TraduzirPeriodicidade(period);
            }
        }

        private string TraduzirPeriodicidade(string code)
        {
            switch (code)
            {
                case "D": return "Diária";
                case "S": return "Semanal";
                case "M": return "Mensal";
                case "A": return "Anual";
                default: return code;
            }
        }
        private string GerarChavePeriodo(string periodicidade, DateTime dt, int ano, int mes, int semana)
        {
            switch (periodicidade)
            {
                case "Diária": return dt.ToString("yyyyMMdd");
                case "Semanal": return $"{ano}-S{semana}";
                case "Mensal": return $"{ano}-{mes:D2}";
                case "Anual": return $"{ano}";
                default: return dt.ToString("yyyyMMdd");
            }
        }
        private void Button0_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                this.UIAPIRawForm.Freeze(true);
                _linhasExcluidas.Clear();
                string codigo = this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Code").Value.Trim();
                string ano = this.EditText5.Value.Trim();
                string mes = this.EditText6.Value.Trim();

                if (string.IsNullOrEmpty(codigo))
                {
                    SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                        "Selecione um Código de Índice antes de carregar.",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                    return;
                }

                SAPbouiCOM.DBDataSource oDB = this.UIAPIRawForm.DataSources.DBDataSources.Item("@IND_IDX1");
                SAPbouiCOM.Conditions oConds = (SAPbouiCOM.Conditions)SAPbouiCOM.Framework.Application.SBO_Application.CreateObject(
                    SAPbouiCOM.BoCreatableObjectType.cot_Conditions);

                // Filtro obrigatório: Código do Índice
                SAPbouiCOM.Condition oCond = oConds.Add();
                oCond.Alias = "Code";
                oCond.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                oCond.CondVal = codigo;

                // Filtro opcional: Ano
                if (!string.IsNullOrEmpty(ano))
                {
                    oCond.Relationship = SAPbouiCOM.BoConditionRelationship.cr_AND;
                    oCond = oConds.Add();
                    oCond.Alias = "U_Ano";
                    oCond.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCond.CondVal = ano;
                }

                // Filtro opcional: Mês
                if (!string.IsNullOrEmpty(mes))
                {
                    oCond.Relationship = SAPbouiCOM.BoConditionRelationship.cr_AND;
                    oCond = oConds.Add();
                    oCond.Alias = "U_Mes";
                    oCond.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCond.CondVal = mes;
                }

                oDB.Query(oConds);
                this.Matrix0.LoadFromDataSource();

                oDB.Query(oConds);
                this.Matrix0.LoadFromDataSource();

                if (this.Matrix0.RowCount > 0)
                {
                    this.Matrix0.Columns.Item("colData").TitleObject.Sort(SAPbouiCOM.BoGridSortType.gst_Descending);
                }

                this.Matrix0.AutoResizeColumns();
                this.Matrix0.AutoResizeColumns();

                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    $"Carregamento concluído: {this.Matrix0.RowCount} registro(s) encontrado(s).",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Erro ao carregar dados: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                this.UIAPIRawForm.Freeze(false);
            }
        }

        private void Button1_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                this.UIAPIRawForm.Freeze(true);

                string codigo = this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Code").Value.Trim();
                if (string.IsNullOrEmpty(codigo))
                {
                    SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                        "Selecione um Código de Índice antes de inserir uma linha.",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                    return;
                }

                SAPbouiCOM.DBDataSource oDB = this.UIAPIRawForm.DataSources.DBDataSources.Item("@IND_IDX1");

                // Salva no DataSource o que já foi digitado na tela antes de adicionar nova linha
                if (this.Matrix0.RowCount > 0)
                    this.Matrix0.FlushToDataSource();
                else
                    oDB.Clear();

                oDB.InsertRecord(oDB.Size);
                int novoIndice = oDB.Size - 1;

                oDB.SetValue("Code", novoIndice, codigo);
                oDB.SetValue("U_DataCad", novoIndice, DateTime.Now.ToString("yyyyMMdd"));
                oDB.SetValue("U_UserSign", novoIndice, SAPbouiCOM.Framework.Application.SBO_Application.Company.UserName);

                this.Matrix0.LoadFromDataSource();
                this.Matrix0.Columns.Item("colData").Cells.Item(this.Matrix0.RowCount).Click();
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Erro ao inserir linha: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                this.UIAPIRawForm.Freeze(false);
            }
        }

        private void Button2_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                this.UIAPIRawForm.Freeze(true);

                int linhaSelecionada = this.Matrix0.GetNextSelectedRow(0, SAPbouiCOM.BoOrderType.ot_RowOrder);
                if (linhaSelecionada <= 0)
                {
                    SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                        "Selecione uma linha na grade para excluir.",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                    return;
                }

                SAPbouiCOM.DBDataSource oDB = this.UIAPIRawForm.DataSources.DBDataSources.Item("@IND_IDX1");
                this.Matrix0.FlushToDataSource();
                this.Matrix0.FlushToDataSource();

                string lineIdStr = oDB.GetValue("LineId", linhaSelecionada - 1).Trim();
                if (int.TryParse(lineIdStr, out int lineId) && lineId > 0)
                {
                    _linhasExcluidas.Add(lineId);
                }

                oDB.RemoveRecord(linhaSelecionada - 1);
                this.Matrix0.LoadFromDataSource();

                oDB.RemoveRecord(linhaSelecionada - 1);
                this.Matrix0.LoadFromDataSource();
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Erro ao excluir linha: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                this.UIAPIRawForm.Freeze(false);
            }
        }

        private void Matrix0_ValidateAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (!pVal.ItemChanged || pVal.ColUID != "colData" || pVal.Row <= 0)
                    return;

                this.UIAPIRawForm.Freeze(true);

                var txtData = (SAPbouiCOM.EditText)this.Matrix0.Columns.Item("colData").Cells.Item(pVal.Row).Specific;
                string dataStr = txtData.Value.Trim();

                if (DateTime.TryParseExact(dataStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    int semana = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
                        dt, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

                    this.Matrix0.SetCellWithoutValidation(pVal.Row, "colAno", dt.Year.ToString());
                    this.Matrix0.SetCellWithoutValidation(pVal.Row, "colMes", dt.Month.ToString());
                    this.Matrix0.SetCellWithoutValidation(pVal.Row, "colSem", semana.ToString());
                }
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Erro ao calcular período: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                this.UIAPIRawForm.Freeze(false);
            }
        }


        private void SBO_Application_MenuEvent(ref SAPbouiCOM.MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                // Só atua no BeforeAction para Procurar (1281) ou Adicionar (1282)
                if (!pVal.BeforeAction || (pVal.MenuUID != "1281" && pVal.MenuUID != "1282"))
                    return;

                // Garante que a tela ativa no SAP é exatamente esta instância do FormIndVal
                if (SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm.UniqueID != this.UIAPIRawForm.UniqueID)
                    return;

                LimparTela();

                // Impede o SAP de mudar o modo padrão do form (evita tela amarela sem função)
                BubbleEvent = false;
            }
            catch { }
        }

        private void LimparTela()
        {
            try
            {
                this.UIAPIRawForm.Freeze(true);

                // Limpa os UserDataSources do cabeçalho
                this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Code").Value = "";
                this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Nome").Value = "";
                this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Period").Value = "";

                // Limpa os filtros de Ano e Mês
                this.EditText5.Value = "";
                this.EditText6.Value = "";

                // Limpa a Matrix, o DBDataSource e a lista de exclusões pendentes
                this.UIAPIRawForm.DataSources.DBDataSources.Item("@IND_IDX1").Clear();
                this.Matrix0.Clear();
                _linhasExcluidas.Clear();

                // Devolve o foco para o campo Código do índice
                this.EditText1.Active = true;
            }
            finally
            {
                this.UIAPIRawForm.Freeze(false);
            }
        }

        private void Button3_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            bool gravouComSucesso = false;

            try
            {

                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Aguarde atualizando dados...",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                            System.Windows.Forms.Application.DoEvents();


                string codigo = this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Code").Value.Trim();
                if (string.IsNullOrEmpty(codigo))
                {
                    SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                        "Selecione um Código de Índice antes de gravar.",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                    return;
                }

                this.Matrix0.FlushToDataSource();
                SAPbouiCOM.DBDataSource oDB = this.UIAPIRawForm.DataSources.DBDataSources.Item("@IND_IDX1");

                SAPbobsCOM.Company oCompany = (SAPbobsCOM.Company)SAPbouiCOM.Framework.Application.SBO_Application.Company.GetDICompany();
                SAPbobsCOM.CompanyService oCompService = oCompany.GetCompanyService();
                SAPbobsCOM.GeneralService oGeneralService = oCompService.GetGeneralService("UDO_IND_OIDX");

                // Busca o cabeçalho do índice no UDO
                SAPbobsCOM.GeneralDataParams oParams = (SAPbobsCOM.GeneralDataParams)oGeneralService.GetDataInterface(
                    SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralDataParams);
                oParams.SetProperty("Code", codigo);

                SAPbobsCOM.GeneralData oGeneralData = oGeneralService.GetByParams(oParams);
                SAPbobsCOM.GeneralDataCollection oChildren = oGeneralData.Child("IND_IDX1");

                // Remove do UDO as linhas excluídas na grade
                for (int j = oChildren.Count - 1; j >= 0; j--)
                {
                    int lidBanco = Convert.ToInt32(oChildren.Item(j).GetProperty("LineId"));
                    if (_linhasExcluidas.Contains(lidBanco))
                    {
                        oChildren.Remove(j);
                    }
                }

                string periodTela = this.UIAPIRawForm.DataSources.UserDataSources.Item("UD_Period").Value.Trim();
                var chavesUsadas = new HashSet<string>();

                // 1. Mapeia os LineIds que estão na tela para não conflitar consigo mesmos
                var lineIdsNaTela = new HashSet<int>();
                for (int i = 0; i < oDB.Size; i++)
                {
                    if (int.TryParse(oDB.GetValue("LineId", i).Trim(), out int lid) && lid > 0)
                        lineIdsNaTela.Add(lid);
                }

                // 2. Carrega chaves já existentes no banco (que não estão sendo editadas na tela)
                for (int j = 0; j < oChildren.Count; j++)
                {
                    int lidBanco = Convert.ToInt32(oChildren.Item(j).GetProperty("LineId"));
                    if (lineIdsNaTela.Contains(lidBanco))
                        continue;

                    DateTime dtBanco = Convert.ToDateTime(oChildren.Item(j).GetProperty("U_DataRef"));
                    int anoBanco = Convert.ToInt32(oChildren.Item(j).GetProperty("U_Ano"));
                    int mesBanco = Convert.ToInt32(oChildren.Item(j).GetProperty("U_Mes"));
                    int semBanco = Convert.ToInt32(oChildren.Item(j).GetProperty("U_Semana"));

                    chavesUsadas.Add(GerarChavePeriodo(periodTela, dtBanco, anoBanco, mesBanco, semBanco));
                }

                // 3. Valida todas as linhas da tela antes de gravar qualquer coisa
                for (int i = 0; i < oDB.Size; i++)
                {
                    string dataRefStr = oDB.GetValue("U_DataRef", i).Trim();
                    if (string.IsNullOrEmpty(dataRefStr))
                        continue;

                    DateTime dtRef = DateTime.ParseExact(dataRefStr, "yyyyMMdd", CultureInfo.InvariantCulture);
                    int ano = int.Parse(oDB.GetValue("U_Ano", i).Trim());
                    int mes = int.Parse(oDB.GetValue("U_Mes", i).Trim());
                    int semana = int.Parse(oDB.GetValue("U_Semana", i).Trim());

                    string chave = GerarChavePeriodo(periodTela, dtRef, ano, mes, semana);

                    if (!chavesUsadas.Add(chave))
                    {
                        SAPbouiCOM.Framework.Application.SBO_Application.MessageBox(
                            $"Já existe um valor lançado para este período (Linha {i + 1} - {dtRef:dd/MM/yyyy}). Remova a duplicidade antes de gravar.",
                            1, "Ok", "", "");
                        return;
                    }
                }

                // Atualiza linhas existentes ou adiciona novas (preservando outros meses/anos filtrados)
                for (int i = 0; i < oDB.Size; i++)
                {
                    string dataRefStr = oDB.GetValue("U_DataRef", i).Trim();
                    string valorStr = oDB.GetValue("U_Valor", i).Trim();

                    if (string.IsNullOrEmpty(dataRefStr))
                        continue;

                    DateTime dtRef = DateTime.ParseExact(dataRefStr, "yyyyMMdd", CultureInfo.InvariantCulture);
                    double valor = double.Parse(valorStr, CultureInfo.InvariantCulture);
                    int ano = int.Parse(oDB.GetValue("U_Ano", i).Trim());
                    int mes = int.Parse(oDB.GetValue("U_Mes", i).Trim());
                    int semana = int.Parse(oDB.GetValue("U_Semana", i).Trim());
                    string userSign = oDB.GetValue("U_UserSign", i).Trim();
                    string lineIdStr = oDB.GetValue("LineId", i).Trim();

                    SAPbobsCOM.GeneralData oChild = null;

                    // Se a linha já tinha LineId, localiza no UDO para atualizar
                    if (int.TryParse(lineIdStr, out int lineId) && lineId > 0)
                    {
                        for (int j = 0; j < oChildren.Count; j++)
                        {
                            if (Convert.ToInt32(oChildren.Item(j).GetProperty("LineId")) == lineId)
                            {
                                oChild = oChildren.Item(j);
                                break;
                            }
                        }
                    }

                    if (oChild == null)
                    {
                        oChild = oChildren.Add();
                        oChild.SetProperty("U_DataCad", DateTime.Now);
                    }

                    oChild.SetProperty("U_DataRef", dtRef);
                    oChild.SetProperty("U_Ano", ano);
                    oChild.SetProperty("U_Mes", mes);
                    oChild.SetProperty("U_Semana", semana);
                    oChild.SetProperty("U_Valor", valor);
                    oChild.SetProperty("U_UserSign", userSign);
                }

                oGeneralService.Update(oGeneralData);

                _linhasExcluidas.Clear();

                gravouComSucesso = true;

                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Valores gravados com sucesso!",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Success);

                // Recarrega a grade para atualizar os LineIds gravados
                Button0_ClickAfter(sboObject, pVal);
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Erro ao gravar valores: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                if (!gravouComSucesso)
                {
                    SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                        "",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_None);
                }
            }

        }
    }
}
