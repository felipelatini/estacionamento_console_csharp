using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_Framework;

try
{
    #region ..:: Verifica o SO ::..

        Result result = Functions.IsWindows();
        if (!result.Success) throw new Exception(result.Error);

        bool isWindows = true;
        if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

        string bar;
        if (isWindows) bar = "\\"; else bar = "//";

        string baseDirectory = Directory.GetCurrentDirectory();
        string pathDirectory = (baseDirectory + bar + "files");

        if (!Directory.Exists(pathDirectory)) Directory.CreateDirectory(pathDirectory);

    #endregion

    result = CompanyBLL.Select(isWindows);
    if (!result.Success) throw new Exception(result.Error);
    List<Company>? lCompany = result.ResultObject as List<Company>;
    lCompany ??= [];

    List<User> lUser = [];
    List<VehicleType> lVehicleType = [];
    List<MonthlyPayer> lMonthlyPayer = [];
    List<PriceTable> lPriceTable = [];
    List<Registration> lRegistration = [];

    int iCount = 1;
    int iProcess = 0;

    Company? companySelected = null;
    Company? companyEdit = null;

    User? userSelected = null;
    User? userEdit = null;

    VehicleType? vehicleTypeEdit = null;

    PriceTable? priceTableEdit = null;

    MonthlyPayer? monthlyPayerEdit = null;

    bool bContinue1 = true;
    while (bContinue1)
    {
        int iTotalCaracteres = 109;
        string sDescription = "";

        #region .:: Header ::..

            if (iProcess != 5)
            {
                Console.Clear();
                Console.WriteLine("========================================================================================================================");
                Console.WriteLine("==                                    SISTEMA DE GERENCIAMENTO DE ESTACIONAMENTOS                                     ==");
                Console.WriteLine("========================================================================================================================");
                Console.WriteLine("========================================================================================================================");
                Console.WriteLine("== CRIADO POR: FELIPE LATINI GAUDÊNCIO                                                                                ==");
                Console.WriteLine("========================================================================================================================");

                iTotalCaracteres = 109;
                sDescription = "";

                if (companySelected != null)
                {
                    companySelected.Name ??= "";

                    sDescription = companySelected.Name;
                    if (sDescription.Length > 105) sDescription = sDescription[..105];
                    else sDescription = sDescription.PadRight(105, ' ');

                    Console.WriteLine("== EMPRESA: " + sDescription + " ==");
                }

                if (userSelected == null)
                    Console.WriteLine("========================================================================================================================");
                else
                {
                    userSelected.Name ??= "";

                    sDescription = userSelected.Name;
                    if (sDescription.Length > 105) sDescription = sDescription[..105];
                    else sDescription = sDescription.PadRight(105, ' ');

                    Console.WriteLine("== USUÁRIO: " + sDescription + " ==");
                    Console.WriteLine("========================================================================================================================");
                }
            }

        #endregion

        bool bContinueRegister = true;
        bool bInputRegister = true;
        string? sInputRegister = "";

        bool bOption = true;
        bool bContinue2 = true;
        while (bContinue2)
        {
            switch (iProcess)
            {
                #region ..:: SELECT COMPANY ::..

                    case 0:

                        Console.WriteLine("== SELECIONE A EMPRESA:                                                                                               ==");

                        iCount = 1;

                        foreach(Company com in lCompany)
                        {
                            com.Identifier ??= "";
                            com.Name ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            string sIdentifier = "";

                            if (com.Identifier.Length == 11)
                            {
                                sIdentifier = com.Identifier[..3] + "." + com.Identifier.Substring(3, 3) + "." + com.Identifier.Substring(6, 3) + "-" + 
                                    com.Identifier.Substring(9, 2);
                            }
                            else if (com.Identifier.Length == 14)
                            {
                                sIdentifier = com.Identifier[..2] + "." + com.Identifier.Substring(2, 3) + "." + com.Identifier.Substring(5, 3) + "/" + 
                                    com.Identifier.Substring(8, 4) + "-" + com.Identifier.Substring(12, 2);
                            }

                            sDescription = sIdentifier + " - " + com.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lCompany.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVA EMPRESA".PadRight(iTotalCaracteres, ' ');

                        Console.WriteLine("== ["+ (lCompany.Count + 1) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER COMPANY ::..

                    case 1:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DA EMPRESA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        Company company = new();

                        while (bInputRegister)
                        {
                            bool bContinue = true;

                            if (string.IsNullOrEmpty(company.Identifier))
                            {
                                Console.WriteLine("DIGITE O CNPJ/CPF DA EMPRESA: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 0;

                                    bContinue = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                } 
                                else
                                {
                                    company.Identifier = sInputRegister;
                                    bContinue = true;
                                }                                
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE O NOME DA EMPRESA:");
                                sInputRegister = Console.ReadLine();

                                if (!string.IsNullOrEmpty(sInputRegister))
                                {
                                    company.Name = sInputRegister;

                                    bContinueRegister = true;
                                    bInputRegister = false;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = CompanyBLL.Insert(company, lCompany, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("EMPRESA INCLUIDA COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }
                        }

                        iProcess = 0;

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: SELECT USER ::..

                    case 2:

                        Console.WriteLine("== SELECIONE O USUÁRIO:                                                                                               ==");

                        iCount = 1;

                        foreach(User use in lUser)
                        {
                            use.Identifier ??= "";
                            use.Name ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            string sIdentifier = "";

                            if (use.Identifier.Length == 11)
                            {
                                sIdentifier = use.Identifier[..3] + "." + use.Identifier.Substring(3, 3) + "." + use.Identifier.Substring(6, 3) + "-" +
                                    use.Identifier.Substring(9, 2);
                            }

                            sDescription = sIdentifier + " - " + use.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lUser.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVO USUÁRIO".PadRight(iTotalCaracteres, ' ');

                        Console.WriteLine("== ["+ (lUser.Count + 1) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lUser.Count + 2).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');

                        Console.WriteLine("== ["+ (lUser.Count + 2) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER USER ::..

                    case 3:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DO USUÁRIO                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        User user = new();

                        while (bInputRegister)
                        {
                            bool bContinue = true;

                            if (string.IsNullOrEmpty(user.Identifier))
                            {
                                Console.WriteLine("DIGITE O CPF DO USUÁRIO: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 2;

                                    bContinue = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                } 
                                else
                                {
                                    bContinue = true;
                                    user.Identifier = sInputRegister;
                                }                                
                            }

                            if (bContinue)
                            {
                                if (string.IsNullOrEmpty(user.Name))
                                {
                                    Console.WriteLine("DIGITE O NOME DO USUÁRIO:");
                                    sInputRegister = Console.ReadLine();

                                    if (string.IsNullOrEmpty(sInputRegister)) bContinue = false;
                                    else
                                    {
                                        bContinue = true;
                                        user.Name = sInputRegister;
                                    }                                    
                                }
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE A SENHA DO USUÁRIO:");
                                sInputRegister = Console.ReadLine();

                                if (!string.IsNullOrEmpty(sInputRegister))
                                {
                                    user.Password = sInputRegister;
                                    bInputRegister = false;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = UserBLL.Insert(user, lUser, companySelected, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("USUÁRIO INCLUIDO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }

                            iProcess = 2;
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: USER PASSWORD ::..

                    case 4:

                        Console.WriteLine("DIGITE O SENHA: (VAZIO PARA RETORNAR)");
                        string? sInput = Console.ReadLine();

                        if (string.IsNullOrEmpty(sInput))
                        {
                            iProcess = 2;

                            bOption = false;
                            bContinue2 = false;
                        }
                        else
                        {
                            userSelected ??= new();
                            userSelected.Password ??= "";

                            if (sInput == userSelected.Password)
                            {
                                if (userSelected.Name == "ADMINISTRADOR") iProcess = 5;
                                else
                                {
                                    #region .:: Header ::..

                                        Console.Clear();
                                        Console.WriteLine("========================================================================================================================");
                                        Console.WriteLine("==                                    SISTEMA DE GERENCIAMENTO DE ESTACIONAMENTOS                                     ==");
                                        Console.WriteLine("========================================================================================================================");
                                        Console.WriteLine("========================================================================================================================");
                                        Console.WriteLine("== CRIADO POR: FELIPE LATINI GAUDÊNCIO                                                                                ==");
                                        Console.WriteLine("========================================================================================================================");

                                        iTotalCaracteres = 109;
                                        sDescription = "";

                                        if (companySelected != null)
                                        {
                                            companySelected.Name ??= "";

                                            sDescription = companySelected.Name;
                                            if (sDescription.Length > 105) sDescription = sDescription[..105];
                                            else sDescription = sDescription.PadRight(105, ' ');

                                            Console.WriteLine("== EMPRESA: " + sDescription + " ==");
                                        }

                                        if (userSelected == null)
                                            Console.WriteLine("========================================================================================================================");
                                        else
                                        {
                                            userSelected.Name ??= "";

                                            sDescription = userSelected.Name;
                                            if (sDescription.Length > 105) sDescription = sDescription[..105];
                                            else sDescription = sDescription.PadRight(105, ' ');

                                            Console.WriteLine("== USUÁRIO: " + sDescription + " ==");
                                            Console.WriteLine("========================================================================================================================");
                                        }

                                    #endregion

                                    iProcess = 26;
                                }                                
                            }
                            else
                            {
                                Console.WriteLine("SENHA INVÁLIDA. (5s)");
                                Thread.Sleep(5000);

                                iProcess = 2;
                                bContinue2 = false;
                            }
                        }

                        bOption = false;

                    break;

                #endregion

                #region ..:: ADMINISTRATOR ::..

                    case 5:

                        Console.Clear();
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("==                                    SISTEMA DE GERENCIAMENTO DE ESTACIONAMENTOS                                     ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== CRIADO POR: FELIPE LATINI GAUDÊNCIO                                                                                ==");
                        Console.WriteLine("========================================================================================================================");

                        companySelected ??= new();
                        companySelected.Name ??= "";

                        sDescription = companySelected.Name;
                        if (sDescription.Length > 105) sDescription = sDescription[..105];
                        else sDescription = sDescription.PadRight(105, ' ');

                        Console.WriteLine("== EMPRESA: " + sDescription + " ==");

                        userSelected ??= new();
                        userSelected.Name ??= "";

                        sDescription = userSelected.Name;
                        if (sDescription.Length > 105) sDescription = sDescription[..105];
                        else sDescription = sDescription.PadRight(105, ' ');

                        Console.WriteLine("== USUÁRIO: " + sDescription + " ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("== [1] - CADASTRO DA EMPRESA                                                                                          ==");
                        Console.WriteLine("== [2] - CADASTRO DO USUARIO                                                                                          ==");
                        Console.WriteLine("== [3] - CADASTRO DO TIPO DO VEÍCULO                                                                                  ==");
                        Console.WriteLine("== [4] - CADASTRO DA TABELA DE PREÇO                                                                                  ==");
                        Console.WriteLine("== [5] - CADASTRO DO MENSALISTA                                                                                       ==");
                        Console.WriteLine("== [6] - REGISTRO DO VEÍCULO                                                                                          ==");
                        Console.WriteLine("== [7] - LISTAGEM DE MENSALISTAS                                                                                      ==");
                        Console.WriteLine("== [8] - LISTAGEM DE REGISTROS                                                                                        ==");
                        Console.WriteLine("== [9] - LOGOFF                                                                                                       ==");
                        Console.WriteLine("== [10] - FECHAR                                                                                                      ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine(" ");
                        Console.WriteLine("DIGITE A OPÇÃO DESEJADA:");

                        string? sInputAdministrador = Console.ReadLine();
                        if (string.IsNullOrEmpty(sInputAdministrador))
                        {
                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                            Thread.Sleep(5000);
                        }
                        else
                        {
                            if (!Functions.IsInt(sInputAdministrador))
                            {
                                Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                int iInputAdministrador = int.Parse(sInputAdministrador);

                                if (iInputAdministrador == 1) 
                                {
                                    iProcess = 6;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 2)
                                {
                                    iProcess = 10;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 3)
                                {
                                    iProcess = 14;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 4)
                                {
                                    iProcess = 18;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 5)
                                {
                                    iProcess = 22;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 6)
                                {
                                    iProcess = 25;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 7)
                                {
                                    iProcess = 27;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 8)
                                {
                                    iProcess = 28;
                                    bOption = false;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 9)
                                {
                                    companySelected = null;
                                    userSelected = null;

                                    iProcess = 0;
                                    bContinue2 = false;
                                }
                                else if (iInputAdministrador == 10)
                                {
                                    Environment.Exit(1);
                                }
                                else
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    bOption = false;
                                    bContinue2 = false;
                                }
                            }
                        }

                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER COMPANY - ADMINISTRATOR ::..

                    case 6:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DA EMPRESA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UMA EMPRESA PARA EDITAR OU ESCOLHA UMA OPÇÃO:                                                            ==");

                        iCount = 1;

                        foreach(Company com in lCompany)
                        {
                            com.Identifier ??= "";
                            com.Name ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            string sIdentifier = "";

                            if (com.Identifier.Length == 11)
                            {
                                sIdentifier = com.Identifier[..3] + "." + com.Identifier.Substring(3, 3) + "." + com.Identifier.Substring(6, 3) + "-" +
                                    com.Identifier.Substring(9, 2);
                            }
                            else if (com.Identifier.Length == 14)
                            {
                                sIdentifier = com.Identifier[..2] + "." + com.Identifier.Substring(2, 3) + "." + com.Identifier.Substring(5, 3) + "/" +
                                    com.Identifier.Substring(8, 4) + "-" + com.Identifier.Substring(12, 2);
                            }

                            sDescription = sIdentifier +" - "+ com.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lCompany.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVA EMPRESA".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lCompany.Count + 1) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lCompany.Count + 2).ToString().Length;

                        sDescription = "EXCLUIR EMPRESA".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lCompany.Count + 2) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lCompany.Count + 3).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lCompany.Count + 3) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER COMPANY - EDIT - ADMINISTRATOR ::..

                    case 7:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DA EMPRESA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        #region ..:: Old Data ::..

                            companyEdit ??= new();

                            #region ..:: Identifier ::..

                                companyEdit.Identifier ??= "";

                                sDescription = "";

                                if (companyEdit.Identifier.Length == 11)
                                {
                                    sDescription = companyEdit.Identifier[..3] + "." + companyEdit.Identifier.Substring(3, 3) + "." + 
                                        companyEdit.Identifier.Substring(6, 3) + "-" + companyEdit.Identifier.Substring(9, 2);

                                    iTotalCaracteres = 107;
                                    iTotalCaracteres -= 14;
                                    sDescription = sDescription.PadRight(iTotalCaracteres, ' ');
                                }
                                else if (companyEdit.Identifier.Length == 14)
                                {
                                    sDescription = companyEdit.Identifier[..2] + "." + companyEdit.Identifier.Substring(2, 3) + "." +
                                        companyEdit.Identifier.Substring(5, 3) + "/" + companyEdit.Identifier.Substring(8, 4) + "-" +
                                            companyEdit.Identifier.Substring(12, 2);

                                    iTotalCaracteres = 107;
                                    iTotalCaracteres -= 14;
                                    sDescription = sDescription.PadRight(iTotalCaracteres, ' ');
                                }

                                Console.WriteLine("== CNPJ/CPF DA EMPRESA: " + sDescription + " ==");

                            #endregion

                            #region ..:: Name ::..

                                iTotalCaracteres = 87;

                                companyEdit.Name ??= "";
                                sDescription = companyEdit.Name;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== NOME ANTERIOR DA EMPRESA : "+ sDescription +" ==");
                                Console.WriteLine("");

                        #endregion

                        #endregion

                        Company companyCEA = new() { Identifier = companyEdit.Identifier };

                        Console.WriteLine("DIGITE O NOVO NOME DA EMPRESA : (VAZIO PARA RETORNAR)");

                        sInputRegister = Console.ReadLine();

                        if (string.IsNullOrEmpty(sInputRegister))
                        {
                            iProcess = 6;
                            bContinueRegister = false;
                        }
                        else
                        {
                            companyCEA.Name = sInputRegister;
                            bContinueRegister = true;
                        }

                        if (bContinueRegister)
                        {
                            result = CompanyBLL.Update(companyEdit, companyCEA, lCompany, isWindows);

                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("EMPRESA ALTERADA COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }

                            iProcess = 6;
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER COMPANY - NEW - ADMINISTRATOR ::..

                    case 8:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DA EMPRESA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        Company companyCNA = new();

                        while (bInputRegister)
                        {
                            bool bContinue = true;

                            if (string.IsNullOrEmpty(companyCNA.Identifier))
                            {
                                Console.WriteLine("DIGITE O CNPJ/CPF DA EMPRESA: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 6;

                                    bContinue = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                }
                                else
                                {
                                    companyCNA.Identifier = sInputRegister;
                                    bContinue = true;
                                }                                
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE O NOME DA EMPRESA:");
                                sInputRegister = Console.ReadLine();

                                if (!string.IsNullOrEmpty(sInputRegister))
                                {
                                    companyCNA.Name = sInputRegister;

                                    bContinueRegister = true;
                                    bInputRegister = false;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = CompanyBLL.Insert(companyCNA, lCompany, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("EMPRESA INCLUIDA COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }
                        }

                        iProcess = 6;
                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER COMPANY - DELETE - ADMINISTRATOR ::..

                    case 9:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DA EMPRESA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UMA EMPRESA PARA EXCLUIR:                                                                                ==");

                        iCount = 1;

                        foreach(Company com in lCompany)
                        {
                            com.Identifier ??= "";
                            com.Name ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            string sIdentifier = "";

                            if (com.Identifier.Length == 11)
                            {
                                sIdentifier = com.Identifier[..3] + "." + com.Identifier.Substring(3, 3) + "." + com.Identifier.Substring(6, 3) + "-" +
                                    com.Identifier.Substring(9, 2);
                            }
                            else if (com.Identifier.Length == 14)
                            {
                                sIdentifier = com.Identifier[..2] + "." + com.Identifier.Substring(2, 3) + "." + com.Identifier.Substring(5, 3) + "/" +
                                    com.Identifier.Substring(8, 4) + "-" + com.Identifier.Substring(12, 2);
                            }

                            sDescription = sIdentifier +" - "+ com.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lCompany.Count + 1).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lCompany.Count + 1) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER USER - ADMINISTRATOR ::..

                    case 10:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DO USUÁRIO                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UM USUÁRIO PARA EDITAR OU ESCOLHA UMA OPÇÃO:                                                             ==");

                        iCount = 1;

                        foreach(User use in lUser)
                        {
                            use.Identifier ??= "";
                            use.Name ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            string sIdentifier = "";

                            if (use.Identifier.Length == 11)
                            {
                                sIdentifier = use.Identifier[..3] + "." + use.Identifier.Substring(3, 3) + "." + use.Identifier.Substring(6, 3) + "-" +
                                    use.Identifier.Substring(9, 2);
                            }

                            sDescription = sIdentifier +" - "+ use.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lUser.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVO USUÁRIO".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lUser.Count + 1) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lUser.Count + 2).ToString().Length;

                        sDescription = "EXCLUIR USUÁRIO".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lUser.Count + 2) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lUser.Count + 3).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lUser.Count + 3) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER USER - EDIT - ADMINISTRATOR ::..

                    case 11:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DO USUÁRIO                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        #region ..:: Old Data ::..

                            userEdit ??= new();

                            #region ..:: Identifier ::..
                        
                                userEdit.Identifier ??= "";

                                iTotalCaracteres = 98;

                                sDescription = userEdit.Identifier[..3] + "." + userEdit.Identifier.Substring(3, 3) + "." +
                                    userEdit.Identifier.Substring(6, 3) + "-" + userEdit.Identifier.Substring(9, 2);                            

                                sDescription = sDescription.PadRight(iTotalCaracteres, ' ');
                    
                                Console.WriteLine("== CPF DO USUÁRIO: " + sDescription + " ==");

                            #endregion

                            #region ..:: Name ::..

                                userEdit.Name ??= "";

                                if (userEdit.Name == "ADMINISTRADOR")
                                {
                                    iTotalCaracteres = 97;
                                    sDescription = userEdit.Name;

                                    if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                    else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                    Console.WriteLine("== NOME DO USUÁRIO: " + sDescription + " ==");
                                }
                                else
                                {
                                    iTotalCaracteres = 88;
                                    sDescription = userEdit.Name;

                                    if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                    else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                    Console.WriteLine("== NOME ANTERIOR DO USUÁRIO: " + sDescription + " ==");                        
                                }

                            #endregion

                            #region ..:: Password ::..

                                userEdit.Password ??= "";

                                iTotalCaracteres = 87;                    
                                sDescription = userEdit.Password;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== SENHA ANTERIOR DO USUÁRIO: " + sDescription + " ==");
                                Console.WriteLine("");

                        #endregion

                        #endregion

                        User userUEA = new() { Identifier = userEdit.Identifier };

                        if (userEdit.Name == "ADMINISTRADOR")
                        {
                            userUEA.Name = userEdit.Name;

                            Console.WriteLine("DIGITE A NOVA SENHA DO USUÁRIO: (VAZIO PARA RETORNAR)");
                            sInputRegister = Console.ReadLine();

                            if (string.IsNullOrEmpty(sInputRegister))
                            {
                                iProcess = 10;
                                bContinueRegister = false;
                            } 
                            else
                            {
                                userUEA.Password = sInputRegister;
                                bContinueRegister = true;
                            }
                        }
                        else
                        {
                            bInputRegister = true;

                            while (bInputRegister)
                            {
                                bool bContinue = true;

                                if (string.IsNullOrEmpty(userUEA.Name))
                                {
                                    Console.WriteLine("DIGITE O NOVO NOME DO USUÁRIO: (VAZIO PARA RETORNAR)");
                                    sInputRegister = Console.ReadLine();

                                    if (string.IsNullOrEmpty(sInputRegister))
                                    {
                                        iProcess = 10;
                                        bContinue = false;
                                        bContinueRegister = false;
                                    } 
                                    else
                                    {
                                        userUEA.Name = sInputRegister;
                                        bContinue = true;
                                    }
                                }

                                if (bContinue)
                                {
                                    Console.WriteLine("DIGITE A NOVA SENHA DO USUÁRIO:");
                                    sInputRegister = Console.ReadLine();

                                    if (!string.IsNullOrEmpty(sInputRegister))
                                    {
                                        userUEA.Password = sInputRegister;
                                        bInputRegister = false;
                                        bContinueRegister = true;
                                    }
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = UserBLL.Update(userEdit, userUEA, lUser, companySelected, isWindows);

                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("USUÁRIO ALTERADO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }

                            iProcess = 10;
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER USER - NEW - ADMINISTRATOR ::..

                    case 12:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DO USUÁRIO                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        User userUNA = new();

                        while (bInputRegister)
                        {
                            bool bContinueUNA = true;

                            if (string.IsNullOrEmpty(userUNA.Identifier))
                            {
                                Console.WriteLine("DIGITE O CPF DO USUÁRIO: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 10;

                                    bContinueUNA = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                }
                                else
                                {
                                    userUNA.Identifier = sInputRegister;
                                    bContinueUNA = true;
                                }                                
                            }

                            if (bContinueUNA)
                            {
                                if (string.IsNullOrEmpty(userUNA.Name))
                                {
                                    Console.WriteLine("DIGITE O NOME DO USUÁRIO:");
                                    sInputRegister = Console.ReadLine();

                                    if (string.IsNullOrEmpty(sInputRegister)) bContinueUNA = false;
                                    else
                                    {
                                        userUNA.Name = sInputRegister;
                                        bContinueUNA = true;
                                    }
                                }
                            }

                            if (bContinueUNA)
                            {
                                Console.WriteLine("DIGITE A SENHA DO USUÁRIO:");
                                sInputRegister = Console.ReadLine();

                                if (!string.IsNullOrEmpty(sInputRegister))
                                {
                                    userUNA.Password = sInputRegister;
                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = UserBLL.Insert(userUNA, lUser, companySelected, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("USUÁRIO INCLUIDO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }
                        }

                        iProcess = 10;
                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER USER - DELETE - ADMINISTRATOR ::..

                    case 13:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                 CADASTRO DO USUÁRIO                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UM USUÁRIO PARA EXCLUIR:                                                                                 ==");

                        iCount = 1;

                        foreach(User use in lUser)
                        {
                            use.Identifier ??= "";
                            use.Name ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            string sIdentifier = "";

                            if (use.Identifier.Length == 11)
                            {
                                sIdentifier = use.Identifier[..3] + "." + use.Identifier.Substring(3, 3) + "." + use.Identifier.Substring(6, 3) + "-" +
                                    use.Identifier.Substring(9, 2);
                            }

                            sDescription = sIdentifier + " - " + use.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lUser.Count + 1).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lUser.Count + 1) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER VEHICLE TYPE - ADMINISTRATOR ::..

                    case 14:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO TIPO DO VEÍCULO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UM TIPO DO VEÍCULO PARA EDITAR OU ESCOLHA UMA OPÇÃO:                                                     ==");

                        iCount = 1;

                        foreach(VehicleType veh in lVehicleType)
                        {
                            veh.Description ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            sDescription = veh.Description;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lVehicleType.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVO TIPO DO VEÍCULO".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lVehicleType.Count + 1) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lVehicleType.Count + 2).ToString().Length;

                        sDescription = "EXCLUIR TIPO DO VEÍCULO".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lVehicleType.Count + 2) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lVehicleType.Count + 3).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lVehicleType.Count + 3) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER VEHICLE TYPE - EDIT - ADMINISTRATOR ::..

                    case 15:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO TIPO DO VEÍCULO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        #region ..:: Old Data ::..

                            vehicleTypeEdit ??= new();

                            #region ..:: Description ::..

                                vehicleTypeEdit.Description ??= "";

                                iTotalCaracteres = 75;
                                sDescription = vehicleTypeEdit.Description;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== DESCRIÇÃO ANTERIOR DO TIPO DO VEÍCULO: " + sDescription + " ==");                        

                            #endregion

                            #region ..:: Password ::..

                                iTotalCaracteres = 78;                    
                                sDescription = Convert.ToString(vehicleTypeEdit.NumberParkingSpaces);

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== NÚMERO DE VAGAS DO TIPO DO VEÍCULO: " + sDescription + " ==");
                                Console.WriteLine("");

                            #endregion

                        #endregion

                        VehicleType vehicleTypeVTEA = new();

                        bInputRegister = true;

                        while (bInputRegister)
                        {
                            bool bContinue = true;

                            if (string.IsNullOrEmpty(vehicleTypeVTEA.Description))
                            {
                                Console.WriteLine("DIGITE A DESCRIÇÃO DO TIPO DO VEÍCULO: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 14;

                                    bContinue = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                } 
                                else
                                {
                                    vehicleTypeVTEA.Description = sInputRegister;
                                    bContinue = true;
                                }
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE O NÚMERO DE VAGAS DO TIPO DO VEÍCULO:");
                                sInputRegister = Console.ReadLine();

                                try { int i = Convert.ToInt32(sInputRegister); } 
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("NÚMERO DE VAGAS INVÁLIDO!!! (5s)");
                                    Thread.Sleep(5000);
                                }

                                if (!string.IsNullOrEmpty(sInputRegister))
                                {
                                    vehicleTypeVTEA.NumberParkingSpaces = Convert.ToInt32(sInputRegister);
                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = VehicleTypeBLL.Update(vehicleTypeEdit, vehicleTypeVTEA, lVehicleType, companySelected, isWindows);

                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("TIPO DO VEÍCULO ALTERADO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }

                            iProcess = 14;
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER VEHICLE TYPE - NEW - ADMINISTRATOR ::..

                    case 16:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO TIPO DO VEÍCULO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        VehicleType vehicleTypeVTNA = new();

                        while (bInputRegister)
                        {
                            bool bContinueVTNA = true;

                            if (string.IsNullOrEmpty(vehicleTypeVTNA.Description))
                            {
                                Console.WriteLine("DIGITE A DESCRIÇÃO DO TIPO DO VEÍCULO: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 14;

                                    bContinueVTNA = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                }
                                else
                                {
                                    vehicleTypeVTNA.Description = sInputRegister;
                                    bContinueVTNA = true;
                                }                                
                            }

                            if (bContinueVTNA)
                            {
                                Console.WriteLine("DIGITE O NÚMERO DE VAGAS DO TIPO DO VEÍCULO:");
                                sInputRegister = Console.ReadLine();

                                try { int i = Convert.ToInt32(sInputRegister); }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("NÚMERO DE VAGAS INVÁLIDO!!! (5s)");
                                    Thread.Sleep(5000);
                                }

                                if (!string.IsNullOrEmpty(sInputRegister))
                                {
                                    vehicleTypeVTNA.NumberParkingSpaces = Convert.ToInt32(sInputRegister);

                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = VehicleTypeBLL.Insert(vehicleTypeVTNA, lVehicleType, companySelected, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("TIPO DO VEÍCULO INCLUIDO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }
                        }

                        iProcess = 14;
                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER VEHICLE TYPE - DELETE - ADMINISTRATOR ::..

                    case 17:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO TIPO DO VEÍCULO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UM TIPO DO VEÍCULO PARA EXCLUIR:                                                                         ==");

                        iCount = 1;

                        foreach(VehicleType veh in lVehicleType)
                        {
                            veh.Description ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            sDescription = veh.Description;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lVehicleType.Count + 1).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lVehicleType.Count + 1) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER PRICE TABLE - ADMINISTRATOR ::..

                    case 18:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO TABELA DE PREÇO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UMA TABELA DE PREÇO PARA EDITAR OU ESCOLHA UMA OPÇÃO:                                                    ==");

                        iCount = 1;

                        foreach(PriceTable pri in lPriceTable)
                        {
                            pri.VehicleType ??= new();
                            pri.VehicleType.Description ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            sDescription = pri.VehicleType.Description + " - " + pri.Minutes + " minutos";
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lPriceTable.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVA TABELA DE PREÇO".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lPriceTable.Count + 1) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lPriceTable.Count + 2).ToString().Length;

                        sDescription = "EXCLUIR TABELA DE PREÇO".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lPriceTable.Count + 2) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lPriceTable.Count + 3).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lPriceTable.Count + 3) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER PRICE TABLE - EDIT - ADMINISTRATOR ::..

                    case 19:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DA TABELA DE PREÇO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        #region ..:: Old Data ::..

                            priceTableEdit ??= new();

                            #region ..:: Vehicle Type Description ::..
                                
                                priceTableEdit.VehicleType ??= new();
                                priceTableEdit.VehicleType.Description ??= "";

                                iTotalCaracteres = 69;
                                sDescription = priceTableEdit.VehicleType.Description;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== TIPO DO VEÍCULO ANTERIOR DA TABELA DE PREÇO: "+ sDescription +" ==");                        

                            #endregion

                            #region ..:: Minutes ::..

                                iTotalCaracteres = 86;
                                sDescription = Convert.ToString(priceTableEdit.Minutes);

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== MINUTOS DA TABELA DE PREÇO: " + sDescription + " ==");

                            #endregion

                            #region ..:: Value ::..

                                iTotalCaracteres = 88;                    
                                sDescription = priceTableEdit.Value.ToString("N2");

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== VALOR DA TABELA DE PREÇO: " + sDescription + " ==");
                                Console.WriteLine("");

                            #endregion

                        #endregion

                        PriceTable priceTablePTEA = new() { VehicleType = new() };

                        bInputRegister = true;

                        while (bInputRegister)
                        {
                            bool bContinue = true;

                            if (string.IsNullOrEmpty(priceTablePTEA.VehicleType.Description))
                            {
                                iCount = 0;
                                foreach(VehicleType veh in lVehicleType)
                                {
                                    Console.WriteLine("["+ (iCount + 1) +"] - "+ veh.Description);
                                    iCount++;
                                }

                                Console.WriteLine("");
                                Console.WriteLine("ESCOLHA UM TIPO DE VEÍCULO DA TABELA DE PREÇO: (VAZIO PARA RETORNAR)");

                                sInputRegister = Console.ReadLine();
                                sInputRegister ??= "";

                                if (!Functions.IsInt(sInputRegister))
                                {
                                    if (string.IsNullOrEmpty(sInputRegister))
                                    {
                                        iProcess = 18;

                                        bContinue = false;
                                        bInputRegister = false;
                                        bContinueRegister = false;
                                    }
                                    else
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);

                                        bContinue = false;
                                    }
                                }
                                else
                                {
                                    int iInput = int.Parse(sInputRegister);

                                    if (iInput == 0)
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);

                                        bContinue = false;
                                    }
                                    else
                                    {
                                        if (iInput <= lVehicleType.Count)
                                        {
                                            priceTablePTEA.VehicleType = lVehicleType[iInput - 1];
                                            bContinue = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            bContinue = false;
                                        }
                                    }
                                }
                            }

                            if (bContinue)
                            {
                                if (priceTablePTEA.Minutes == 0)
                                {
                                    Console.WriteLine("DIGITE OS MINUTOS DA TABELA DE PREÇO:");
                                    sInputRegister = Console.ReadLine();

                                    try { int i = Convert.ToInt32(sInputRegister); }
                                    catch
                                    {
                                        sInputRegister = "";

                                        Console.WriteLine("MINUTOS INVÁLIDOS!!! (5s)");
                                        Thread.Sleep(5000);

                                        bContinue = false;
                                    }

                                    if (!string.IsNullOrEmpty(sInputRegister))
                                    {
                                        priceTablePTEA.Minutes = Convert.ToInt32(sInputRegister);
                                        bContinue = true;
                                    }
                               }
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE O VALOR DA TABELA DE PREÇO: (',' - Separador decimal)");

                                sInputRegister = Console.ReadLine();
                                sInputRegister ??= "";

                                try 
                                { 
                                    double i = Convert.ToDouble(sInputRegister.Replace(".",""));
                                    priceTablePTEA.Value = Convert.ToDouble(i.ToString("N2"));

                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("VALOR INVÁLIDO!!! (5s)");
                                    Thread.Sleep(5000);

                                    bContinue = false;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = PriceTableBLL.Update(priceTableEdit, priceTablePTEA, lPriceTable, companySelected, isWindows);

                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("TABELA DE PREÇO ALTERADO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }

                            iProcess = 18;
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER PRICE TABLE - NEW - ADMINISTRATOR ::..

                    case 20:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DA TABELA DE PREÇO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        PriceTable priceTablePTNA = new() { VehicleType = new() };

                        while (bInputRegister)
                        {
                            bool bContinuePTNA = true;

                            if (string.IsNullOrEmpty(priceTablePTNA.VehicleType.Description))
                            {
                                Console.WriteLine("");

                                iCount = 0;
                                foreach (VehicleType veh in lVehicleType)
                                {
                                    Console.WriteLine("[" + (iCount+1) + "] " + veh.Description);
                                    iCount++;
                                }

                                Console.WriteLine("");
                                Console.WriteLine("ESCOLHA UM TIPO DE VEÍCULO DA TABELA DE PREÇO: (VAZIO PARA RETORNAR)");

                                sInputRegister = Console.ReadLine();
                                sInputRegister ??= "";

                                if (!Functions.IsInt(sInputRegister))
                                {
                                    if (string.IsNullOrEmpty(sInputRegister))
                                    {
                                        iProcess = 18;

                                        bContinuePTNA = false;
                                        bInputRegister = false;
                                        bContinueRegister = false;
                                    }
                                    else
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);

                                        bContinuePTNA = false;
                                    }
                                }
                                else
                                {
                                    int iInput = int.Parse(sInputRegister);

                                    if (iInput == 0)
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);

                                        bContinuePTNA = false;
                                    }
                                    else
                                    {
                                        if (iInput <= lVehicleType.Count)
                                        {
                                            priceTablePTNA.VehicleType = lVehicleType[iInput - 1];
                                            bContinuePTNA = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            bContinuePTNA = false;
                                        }
                                    }
                                }
                            }

                            if (bContinuePTNA)
                            {
                                if (priceTablePTNA.Minutes == 0)
                                {
                                    Console.WriteLine("DIGITE OS MINUTOS DA TABELA DE PREÇO:");
                                    sInputRegister = Console.ReadLine();

                                    try { int i = Convert.ToInt32(sInputRegister); }
                                    catch
                                    {
                                        sInputRegister = "";

                                        Console.WriteLine("MINUTOS INVÁLIDOS!!! (5s)");
                                        Thread.Sleep(5000);

                                        bContinuePTNA = false;
                                    }

                                    if (!string.IsNullOrEmpty(sInputRegister))
                                    {
                                        priceTablePTNA.Minutes = Convert.ToInt32(sInputRegister);
                                        bContinuePTNA = true;
                                    }
                                }
                            }

                            if (bContinuePTNA)
                            {
                                Console.WriteLine("DIGITE O VALOR DA TABELA DE PREÇO:");
                                sInputRegister = Console.ReadLine();

                                try 
                                {
                                    double i = Convert.ToDouble(sInputRegister);
                                    priceTablePTNA.Value = Convert.ToDouble(i.ToString("N2"));

                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("VALOR INVÁLIDO!!! (5s)");
                                    Thread.Sleep(5000);

                                    bContinuePTNA = false;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = PriceTableBLL.Insert(priceTablePTNA, lPriceTable, companySelected, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("TABELA DE PREÇO INCLUIDA COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }
                        }

                        iProcess = 18;
                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER PRICE TABLE - DELETE - ADMINISTRATOR ::..

                    case 21:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DA TABELA DE PREÇO                                           ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UMA TABELA DE PREÇO PARA EXCLUIR:                                                                        ==");

                        iCount = 1;

                        foreach(PriceTable pri in lPriceTable)
                        {
                            pri.VehicleType ??= new();
                            pri.VehicleType.Description ??= "";

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            sDescription = pri.VehicleType.Description + " - " + pri.Minutes + " minutos";
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lPriceTable.Count + 1).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lPriceTable.Count + 1) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER MONTHLY PAYER - ADMINISTRATOR ::..

                    case 22:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO MENSALISTA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== SELECIONE UM MENSALISTA PARA EDITAR OU ESCOLHA UMA OPÇÃO:                                                          ==");

                        iCount = 1;

                        foreach(MonthlyPayer mon in lMonthlyPayer)
                        {
                            mon.Vehicle ??= new();

                            iTotalCaracteres = 109;
                            iTotalCaracteres -= iCount.ToString().Length;

                            sDescription = mon.Vehicle.LicensePlate + " - " + mon.Name;
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== ["+ iCount +"] - "+ sDescription + " ==");

                            iCount++;
                        }

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lMonthlyPayer.Count + 1).ToString().Length;

                        sDescription = "CADASTRAR NOVO MENSALISTA".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lMonthlyPayer.Count + 1) + "] - "+ sDescription +" ==");

                        iTotalCaracteres = 109;
                        iTotalCaracteres -= (lMonthlyPayer.Count + 3).ToString().Length;

                        sDescription = "RETORNAR".PadRight(iTotalCaracteres, ' ');
                        Console.WriteLine("== ["+ (lMonthlyPayer.Count + 2) + "] - "+ sDescription +" ==");

                        bContinue2 = false;
                        bOption = true;

                    break;

                #endregion

                #region ..:: REGISTER MONTHLY PAYER - EDIT - ADMINISTRATOR ::..

                    case 23:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO MENSALISTA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        #region ..:: Old Data ::..

                            monthlyPayerEdit ??= new();

                            #region ..:: Vehicle Type Description ::..

                                if (monthlyPayerEdit.Vehicle == null) monthlyPayerEdit.Vehicle = new() { VehicleType = new() };
                                else if (monthlyPayerEdit.Vehicle.VehicleType == null) monthlyPayerEdit.Vehicle.VehicleType = new();

                                monthlyPayerEdit.Vehicle.VehicleType.Description ??= "";

                                iTotalCaracteres = 97;
                                sDescription = monthlyPayerEdit.Vehicle.VehicleType.Description;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== TIPO DO VEÍCULO: "+ sDescription +" ==");                        

                            #endregion

                            #region ..:: License Plate ::..

                                iTotalCaracteres = 96;

                                if (monthlyPayerEdit.Vehicle == null) monthlyPayerEdit.Vehicle = new() { LicensePlate = "" };
                                else if (monthlyPayerEdit.Vehicle.LicensePlate == null) monthlyPayerEdit.Vehicle.LicensePlate = "";

                                sDescription = monthlyPayerEdit.Vehicle.LicensePlate;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== PLACA DO VEÍCULO: " + sDescription + " ==");

                            #endregion

                            #region ..:: Description Vehicle ::..

                                iTotalCaracteres = 92;

                                monthlyPayerEdit.Vehicle ??= new();
                                monthlyPayerEdit.Vehicle.Description ??= "";

                                sDescription = monthlyPayerEdit.Vehicle.Description;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== DESCRIÇÃO DO VEÍCULO: " + sDescription + " ==");

                            #endregion

                            #region ..:: Name Monthly Payer ::..

                                iTotalCaracteres = 87;

                                if (String.IsNullOrEmpty(monthlyPayerEdit.Name)) monthlyPayerEdit.Name = "";
                                sDescription = monthlyPayerEdit.Name;

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== NOME DO MENSALISTA ANTIGO: " + sDescription + " ==");

                            #endregion

                            #region ..:: Limit Date ::..

                                iTotalCaracteres = 94;
                                sDescription = monthlyPayerEdit.EndDate.ToString("dd/MM/yyyy");

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== DATA LIMITE ANTIGA: " + sDescription + " ==");

                            #endregion

                            #region ..:: Value ::..

                                iTotalCaracteres = 86;
                                sDescription = monthlyPayerEdit.Value.ToString("N2");

                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== VALOR DO MENSALISTA ANTIGO: " + sDescription + " ==");
                                Console.WriteLine("");

                            #endregion

                        #endregion

                        monthlyPayerEdit.Vehicle ??= new();
                        monthlyPayerEdit.Vehicle.VehicleType ??= new();

                        MonthlyPayer monthlyPayerEA = new() { Vehicle = new() { 
                            VehicleType = new() { Description = monthlyPayerEdit.Vehicle.VehicleType.Description }, 
                                LicensePlate = monthlyPayerEdit.Vehicle.LicensePlate, Description = monthlyPayerEdit.Vehicle.Description } };

                        bInputRegister = true;

                        while (bInputRegister)
                        {
                            bool bContinue = true;

                            if (string.IsNullOrEmpty(monthlyPayerEA.Name))
                            {
                                Console.WriteLine("DIGITE O NOME DO MENSALISTA: (VAZIO PARA RETORNAR)");
                                sInputRegister = Console.ReadLine();

                                if (string.IsNullOrEmpty(sInputRegister))
                                {
                                    iProcess = 22;

                                    bContinue = false;
                                    bInputRegister = false;
                                    bContinueRegister = false;
                                }
                                else
                                {
                                    monthlyPayerEA.Name = sInputRegister;
                                    bContinue = true;
                                }
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE A DATA LIMITE DA MENSALIDADE: (dd/mm/aaaa)");
                                sInputRegister = Console.ReadLine();

                                try 
                                {
                                    DateTime i = Convert.ToDateTime(sInputRegister);
                                    monthlyPayerEA.EndDate = Convert.ToDateTime(i);

                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("DATA INVÁLIDA!!! (5s)");
                                    Thread.Sleep(5000);

                                    bContinue = false;
                                }
                            }

                            if (bContinue)
                            {
                                Console.WriteLine("DIGITE O VALOR DA MESALIDADE: (',' - Separador decimal)");

                                sInputRegister = Console.ReadLine();
                                sInputRegister ??= "";

                                try 
                                { 
                                    double i = Convert.ToDouble(sInputRegister.Replace(".",""));
                                    monthlyPayerEA.Value = Convert.ToDouble(i.ToString("N2"));
                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("VALOR INVÁLIDO!!! (5s)");
                                    Thread.Sleep(5000);

                                    bContinue = false;
                                }
                            }
                        }

                        if (bContinueRegister)
                        {
                            result = MonthlyPayerBLL.Update(monthlyPayerEdit, monthlyPayerEA, lMonthlyPayer, companySelected, isWindows);

                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("MENSALISTA ALTERADO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }

                            iProcess = 22;
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER MONTHLY PAYER - NEW - ADMINISTRATOR ::..

                    case 24:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                              CADASTRO DO MENSALISTA                                                ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        bContinueRegister = true;
                        bInputRegister = true;
                        sInputRegister = "";

                        MonthlyPayer monthlyPayerNA = new() { Vehicle = new() { VehicleType = new() } };

                        while (bInputRegister)
                        {
                            bool bContinueMPNA = true;

                            if (string.IsNullOrEmpty(monthlyPayerNA.Vehicle.VehicleType.Description))
                            {
                                Console.WriteLine("");

                                iCount = 0;
                                foreach (VehicleType veh in lVehicleType)
                                {
                                    Console.WriteLine("[" + (iCount+1) + "] " + veh.Description);
                                    iCount++;
                                }

                                Console.WriteLine("");
                                Console.WriteLine("ESCOLHA UM TIPO DE VEÍCULO DO MENSALISTA: (VAZIO PARA RETORNAR)");

                                sInputRegister = Console.ReadLine();
                                sInputRegister ??= "";

                                if (!Functions.IsInt(sInputRegister))
                                {
                                    if (string.IsNullOrEmpty(sInputRegister))
                                    {
                                        iProcess = 22;

                                        bContinueMPNA = false;
                                        bInputRegister = false;
                                        bContinueRegister = false;
                                    }
                                    else
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);

                                        bContinueMPNA = false;
                                    }
                                }
                                else
                                {
                                    int iInput = int.Parse(sInputRegister);

                                    if (iInput == 0)
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);

                                        bContinueMPNA = false;
                                    }
                                    else
                                    {
                                        if (iInput <= lVehicleType.Count)
                                        {
                                            monthlyPayerNA.Vehicle.VehicleType = lVehicleType[iInput - 1];
                                            bContinueMPNA = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            bContinueMPNA = false;
                                        }
                                    }
                                }
                            }

                            if (bContinueMPNA)
                            {
                                if (string.IsNullOrEmpty(monthlyPayerNA.Vehicle.LicensePlate))
                                {
                                    Console.WriteLine("DIGITE A PLACA DO VEÍCULO DO MENSALISTA:");
                                    sInputRegister = Console.ReadLine();

                                    if (!string.IsNullOrEmpty(sInputRegister))
                                    {
                                        monthlyPayerNA.Vehicle.LicensePlate = sInputRegister;
                                        bContinueMPNA = true;
                                    }
                                }
                            }

                            if (bContinueMPNA)
                            {
                                if (string.IsNullOrEmpty(monthlyPayerNA.Vehicle.Description))
                                {
                                    Console.WriteLine("DIGITE A DESCRIÇÃO DO VEÍCULO DO MENSALISTA:");
                                    sInputRegister = Console.ReadLine();

                                    if (!string.IsNullOrEmpty(sInputRegister))
                                    {
                                        monthlyPayerNA.Vehicle.Description = sInputRegister;
                                        bContinueMPNA = true;
                                    }
                                }
                            }

                            if (bContinueMPNA)
                            {
                                if (string.IsNullOrEmpty(monthlyPayerNA.Name))
                                {
                                    Console.WriteLine("DIGITE O NOME DO MENSALISTA:");
                                    sInputRegister = Console.ReadLine();

                                    if (!string.IsNullOrEmpty(sInputRegister))
                                    {
                                        monthlyPayerNA.Name = sInputRegister;
                                        bContinueMPNA = true;
                                    }
                                }
                            }

                            if (bContinueMPNA)
                            {
                                Console.WriteLine("DIGITE A DATA LIMITE DA MENSALIDADE: (dd/mm/aaaa)");
                                sInputRegister = Console.ReadLine();

                                try 
                                {
                                    DateTime i = Convert.ToDateTime(sInputRegister);
                                    monthlyPayerNA.EndDate = Convert.ToDateTime(i);

                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("DATA INVÁLIDA!!! (5s)");
                                    Thread.Sleep(5000);

                                    bContinueMPNA = false;
                                }
                            }

                            if (bContinueMPNA)
                            {
                                Console.WriteLine("DIGITE O VALOR DA MESALIDADE: (',' - Separador decimal)");

                                sInputRegister = Console.ReadLine();
                                sInputRegister ??= "";

                                try 
                                { 
                                    double i = Convert.ToDouble(sInputRegister.Replace(".", ""));
                                    monthlyPayerNA.Value = Convert.ToDouble(i.ToString("N2"));

                                    bInputRegister = false;
                                    bContinueRegister = true;
                                }
                                catch
                                {
                                    sInputRegister = "";

                                    Console.WriteLine("VALOR INVÁLIDO!!! (5s)");
                                    Thread.Sleep(5000);

                                    bContinueMPNA = false;
                                }
                            }
                        }


                        if (bContinueRegister)
                        {
                            result = MonthlyPayerBLL.Insert(monthlyPayerNA, lMonthlyPayer, companySelected, isWindows);
                            if (!result.Success)
                            {
                                Console.WriteLine(result.Error + " (5s)");
                                Thread.Sleep(5000);
                            }
                            else
                            {
                                Console.WriteLine("MENSALISTA INCLUIDO COM SUCESSO!!! (5s)");
                                Thread.Sleep(5000);
                            }
                        }

                        iProcess = 22;
                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER REGISTRATION - ADMINISTRATOR ::..

                    case 25:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                               REGISTRO DE VEÍCULOS                                                 ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== DIGITE A PLACA DO VEÍCULO: (VAZIO PARA RETORNAR)                                                                   ==");

                        Registration registration = new() { User = userSelected, Vehicle = new() { VehicleType = new() { } } };

                        bool bMonthlyPayer = false;
                        bool bContinueRA = true;

                        sInputRegister = Console.ReadLine();
                        sInputRegister ??= "";

                        if (string.IsNullOrEmpty(sInputRegister.Trim()))
                        {
                            iProcess = 5;
                            bContinueRA = false;
                            bContinueRegister = false;
                        }
                        else
                        {
                            registration.Vehicle.LicensePlate = Functions.RemoveSpecialCharacter(sInputRegister.ToUpper());
                            bContinueRA = true;
                        }

                        if (bContinueRA)
                        {
                            foreach(MonthlyPayer m in lMonthlyPayer) { m.Vehicle ??= new(); }

                            #pragma warning disable CS8602
                            var mon = lMonthlyPayer.Find(p => p.Vehicle.LicensePlate == registration.Vehicle.LicensePlate);
                            #pragma warning restore CS8602

                            // He's a monthly subscriber.
                            if (mon != null)
                            {
                                registration.Vehicle = mon.Vehicle;

                                if (Convert.ToDateTime(mon.EndDate.ToString("dd/MM/yyyy")) >= Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")))
                                    bMonthlyPayer = true;
                                else bMonthlyPayer = false;
                            }

                            registration.Vehicle ??= new();
                            registration.Vehicle.VehicleType ??= new();

                            #pragma warning disable CS8602
                            var reg = lRegistration.Find(p => p.Vehicle.LicensePlate == registration.Vehicle.LicensePlate && 
                                p.Situation == ESituation.Open);
                            #pragma warning restore CS8602

                            // If the car is not parked.
                            if (reg == null)
                            {
                                while (bInputRegister)
                                {
                                    if (string.IsNullOrEmpty(registration.Vehicle.VehicleType.Description))
                                    {
                                        Console.WriteLine("");

                                        iCount = 0;
                                        foreach (VehicleType veh in lVehicleType)
                                        {
                                            Console.WriteLine("[" + (iCount + 1) + "] " + veh.Description);
                                            iCount++;
                                        }

                                        Console.WriteLine("");
                                        Console.WriteLine("ESCOLHA UM TIPO DE VEÍCULO:");

                                        sInputRegister = Console.ReadLine();
                                        sInputRegister ??= "";

                                        if (!Functions.IsInt(sInputRegister))
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            bContinueRA = false;
                                        }
                                        else
                                        {
                                            int iInput = int.Parse(sInputRegister);

                                            if (iInput == 0)
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                                Thread.Sleep(5000);

                                                bContinueRA = false;
                                            }
                                            else
                                            {
                                                if (iInput <= lVehicleType.Count)
                                                {
                                                    registration.Vehicle.VehicleType = lVehicleType[iInput - 1];
                                                    bContinueRA = true;
                                                }
                                                else
                                                {
                                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                                    Thread.Sleep(5000);

                                                    bContinueRA = false;
                                                }
                                            }
                                        }
                                    }

                                    if (bContinueRA)
                                    {
                                        if (string.IsNullOrEmpty(registration.Vehicle.Description))
                                        {
                                            Console.WriteLine("DIGITE A DESCRIÇÃO DO VEÍCULO:");
                                            sInputRegister = Console.ReadLine();

                                            if (!string.IsNullOrEmpty(sInputRegister))
                                            {
                                                registration.Vehicle.Description = sInputRegister;
                                                bInputRegister = false;
                                            }
                                        }
                                        else bInputRegister = false;
                                    }
                                }

                                #region ..:: Check if there are any parking spaces available. ::..

                                    int iNumberOccupiedParkingSpaces = 0;
                                    int iNumberParkingSpaces = 0;

                                    foreach(VehicleType veh in lVehicleType)
                                    {
                                        registration.Vehicle ??= new();
                                        registration.Vehicle.VehicleType ??= new();

                                        if (registration.Vehicle.VehicleType.Description == veh.Description)
                                        {
                                            iNumberOccupiedParkingSpaces = veh.NumberOccupiedParkingSpaces;
                                            iNumberParkingSpaces = veh.NumberParkingSpaces;
                                            break;
                                        }
                                    }

                                    if ((iNumberOccupiedParkingSpaces + 1) > iNumberParkingSpaces)
                                    {
                                        Console.WriteLine("NÃO EXISTE VAGA PARA ESTE TIPO DE VEÍCULO!!! (5s)");
                                        Thread.Sleep(5000);

                                        bContinueRegister = false;
                                    }
                                    else bContinueRegister = true;

                                #endregion

                                if (bContinueRegister)
                                {
                                    registration.EntryDate = DateTime.Now;
                                    registration.DepartureDate = new DateTime();
                                    registration.Value = 0;
                                    registration.Situation = ESituation.Open;

                                    result = RegistrationBLL.Insert(registration, lRegistration, companySelected, isWindows);
                                    if (!result.Success)
                                    {
                                        Console.WriteLine(result.Error + " (5s)");
                                        Thread.Sleep(5000);
                                    }
                                    else
                                    {
                                        // It occupies the parking space.
                                        foreach (Registration regO in lRegistration)
                                        {
                                            regO.Vehicle ??= new();
                                            regO.Vehicle.VehicleType ??= new();

                                            foreach (VehicleType veh in lVehicleType)
                                            {
                                                if (veh.Description == regO.Vehicle.VehicleType.Description)
                                                    veh.NumberOccupiedParkingSpaces++;
                                            }
                                        }

                                        Console.WriteLine("ENTRADA REGISTRADA COM SUCESSO!!! (5s)");
                                        Thread.Sleep(5000);
                                    }
                                }
                            }
                            else
                            // If the car is not parked.
                            {
                                Registration registrationNew = new()
                                {
                                    User = userSelected,
                                    Vehicle = reg.Vehicle,
                                    EntryDate = reg.EntryDate,
                                    DepartureDate = new DateTime(),
                                    Value = 0,
                                    Situation = ESituation.Open,
                                    bMonthlyPayer = bMonthlyPayer
                                };

                                if (bMonthlyPayer)
                                {
                                    registrationNew.DepartureDate = DateTime.Now;
                                    registrationNew.Value = 0.00;
                                }
                                else
                                {
                                    result = RegistrationBLL.CalculateValue(registrationNew, lPriceTable);
                                    if (!result.Success)
                                    {
                                        Console.WriteLine(result.Error + " (5s)");
                                        Thread.Sleep(5000);

                                        bContinueRA = false;
                                        bContinueRegister = false;
                                    }
                                    else
                                    {
                                        result.ResultObject ??= (DateTime.Now +"#"+ 0);

                                        #pragma warning disable CS8602
                                        string[] aReturn = Convert.ToString(result.ResultObject).Split("#");
                                        #pragma warning restore CS8602

                                        registrationNew.DepartureDate = Convert.ToDateTime(aReturn[0]);
                                        registrationNew.Value = Convert.ToDouble(aReturn[1]);

                                        bContinueRA = true;
                                    }                                    
                                }

                                if (bContinueRA)
                                {
                                    registrationNew.Vehicle ??= new();

                                    if (!bMonthlyPayer)
                                        Console.WriteLine("DESEJA RETIRAR O VEÍCULO ("+ registrationNew.Vehicle.LicensePlate +", VALOR: "+
                                            registrationNew.Value.ToString("N2") + ") ? (S - SIM N - NÃO)");
                                    else
                                        Console.WriteLine("DESEJA RETIRAR O VEÍCULO (" + registrationNew.Vehicle.LicensePlate + 
                                            ", MENSALISTA) ? (S - SIM N - NÃO)");

                                    bContinueRegister = true;
                                    bInputRegister = true;
                                    sInputRegister = "";

                                    while (bInputRegister)
                                    {
                                        sInputRegister = Console.ReadLine();
                                        sInputRegister ??= "";

                                        if ((!sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) && 
                                            (!sInputRegister.Equals("N", StringComparison.CurrentCultureIgnoreCase)))
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA...");
                                            Console.WriteLine("DESEJA RETIRAR O VEÍCULO ("+ registrationNew.Vehicle.LicensePlate +") ? (S - SIM N - NÃO)");
                                        }
                                        else
                                        {
                                            if (sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) bContinueRegister = true;
                                            else bContinueRegister = false;
                                        
                                            bInputRegister = false;
                                        }
                                    }

                                    if (bContinueRegister)
                                    {
                                        registrationNew.Situation = ESituation.Closed;

                                        result = RegistrationBLL.Update(new() { User = reg.User, Vehicle = reg.Vehicle, EntryDate = reg.EntryDate,
                                            DepartureDate = new DateTime(), Value = 0 }, registrationNew, lRegistration, companySelected, isWindows);

                                        if (!result.Success)
                                        {
                                            Console.WriteLine(result.Error + " (5s)");
                                            Thread.Sleep(5000);
                                        }
                                        else
                                        {
                                            // Vacate the parking space.
                                            foreach (Registration regO in lRegistration)
                                            {
                                                regO.Vehicle ??= new();
                                                regO.Vehicle.VehicleType ??= new();

                                                foreach (VehicleType veh in lVehicleType)
                                                {
                                                    if (veh.Description == regO.Vehicle.VehicleType.Description)
                                                        veh.NumberOccupiedParkingSpaces--;
                                                }
                                            }

                                            Console.WriteLine("SAÍDA EFETUADA COM SUCESSO!!! (5s)");
                                            Thread.Sleep(5000);
                                        }
                                    }
                                }
                            }
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: REGISTER REGISTRATION - USER ::..

                    case 26:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                               REGISTRO DE VEÍCULOS                                                 ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");
                        Console.WriteLine("== DIGITE A PLACA DO VEÍCULO: (VAZIO PARA SAIR)                                                                       ==");

                        Registration registrationU = new() { User = userSelected, Vehicle = new() { VehicleType = new() { } } };

                        bool bMonthlyPayerU = false;
                        bool bContinueRU = true;

                        sInputRegister = Console.ReadLine();
                        sInputRegister ??= "";

                        if (string.IsNullOrEmpty(sInputRegister.Trim()))
                        {
                            iProcess = 0;

                            companySelected = new();
                            userSelected = new();

                            bContinueRU = false;
                            bContinueRegister = false;
                        }
                        else
                        {
                            registrationU.Vehicle.LicensePlate = Functions.RemoveSpecialCharacter(sInputRegister.ToUpper());
                            bContinueRU = true;
                        }

                        if (bContinueRU)
                        {
                            foreach (MonthlyPayer m in lMonthlyPayer) { m.Vehicle ??= new(); };

                            #pragma warning disable CS8602
                            var mon = lMonthlyPayer.Find(p => p.Vehicle.LicensePlate == registrationU.Vehicle.LicensePlate);
                            #pragma warning restore CS8602

                            // He's a monthly subscriber.
                            if (mon != null)
                            {
                                registrationU.Vehicle = mon.Vehicle;

                                if (Convert.ToDateTime(mon.EndDate.ToString("dd/MM/yyyy")) >= Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")))
                                    bMonthlyPayerU = true;
                                else bMonthlyPayerU = false;
                            }

                            registrationU.Vehicle ??= new();
                            registrationU.Vehicle.VehicleType ??= new();

                            #pragma warning disable CS8602
                            var reg = lRegistration.Find(p => p.Vehicle.LicensePlate == registrationU.Vehicle.LicensePlate && 
                                p.Situation == ESituation.Open);
                            #pragma warning restore CS8602

                            // If the car is not parked.
                            if (reg == null)
                            {
                                while (bInputRegister)
                                {
                                    if (string.IsNullOrEmpty(registrationU.Vehicle.VehicleType.Description))
                                    {
                                        Console.WriteLine("");

                                        iCount = 0;
                                        foreach (VehicleType veh in lVehicleType)
                                        {
                                            Console.WriteLine("[" + (iCount + 1) + "] " + veh.Description);
                                            iCount++;
                                        }

                                        Console.WriteLine("");
                                        Console.WriteLine("ESCOLHA UM TIPO DE VEÍCULO:");

                                        sInputRegister = Console.ReadLine();
                                        sInputRegister ??= "";

;                                       if (!Functions.IsInt(sInputRegister))
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            bContinueRU = false;
                                        }
                                        else
                                        {
                                            int iInput = int.Parse(sInputRegister);

                                            if (iInput == 0)
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                                Thread.Sleep(5000);

                                                bContinueRU = false;
                                            }
                                            else
                                            {
                                                if (iInput <= lVehicleType.Count)
                                                {
                                                    registrationU.Vehicle.VehicleType = lVehicleType[iInput - 1];
                                                    bContinueRU = true;
                                                }
                                                else
                                                {
                                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                                    Thread.Sleep(5000);

                                                    bContinueRU = false;
                                                }
                                            }
                                        }
                                    }

                                    if (bContinueRU)
                                    {
                                        if (string.IsNullOrEmpty(registrationU.Vehicle.Description))
                                        {
                                            Console.WriteLine("DIGITE A DESCRIÇÃO DO VEÍCULO:");
                                            sInputRegister = Console.ReadLine();

                                            if (!string.IsNullOrEmpty(sInputRegister))
                                            {
                                                registrationU.Vehicle.Description = sInputRegister;
                                                bInputRegister = false;
                                            }
                                        }
                                        else bInputRegister = false;
                                    }
                                }

                                #region ..:: Check if there are any parking spaces available. ::..

                                    int iNumberOccupiedParkingSpaces = 0;
                                    int iNumberParkingSpaces = 0;

                                    foreach(VehicleType veh in lVehicleType)
                                    {
                                        if (registrationU.Vehicle.VehicleType.Description == veh.Description)
                                        {
                                            iNumberOccupiedParkingSpaces = veh.NumberOccupiedParkingSpaces;
                                            iNumberParkingSpaces = veh.NumberParkingSpaces;
                                            break;
                                        }
                                    }

                                    if ((iNumberOccupiedParkingSpaces + 1) > iNumberParkingSpaces)
                                    {
                                        Console.WriteLine("NÃO EXISTE VAGA PARA ESTE TIPO DE VEÍCULO!!! (5s)");
                                        Thread.Sleep(5000);

                                        bContinueRegister = false;
                                    }
                                    else bContinueRegister = true;

                                #endregion

                                if (bContinueRegister)
                                {
                                    registrationU.EntryDate = DateTime.Now;
                                    registrationU.DepartureDate = new DateTime();
                                    registrationU.Value = 0;
                                    registrationU.Situation = ESituation.Open;

                                    result = RegistrationBLL.Insert(registrationU, lRegistration, companySelected, isWindows);
                                    if (!result.Success)
                                    {
                                        Console.WriteLine(result.Error + " (5s)");
                                        Thread.Sleep(5000);
                                    }
                                    else
                                    {
                                        // It occupies the parking space.
                                        foreach (Registration regO in lRegistration)
                                        {
                                            regO.Vehicle ??= new();
                                            regO.Vehicle.VehicleType ??= new();

                                            foreach (VehicleType veh in lVehicleType)
                                            {
                                                if (veh.Description == regO.Vehicle.VehicleType.Description)
                                                    veh.NumberOccupiedParkingSpaces++;
                                            }
                                        }

                                        Console.WriteLine("ENTRADA REGISTRADA COM SUCESSO!!! (5s)");
                                        Thread.Sleep(5000);
                                    }
                                }
                            }
                            else
                            // If the car is not parked.
                            {
                                Registration registrationNew = new()
                                {
                                    User = userSelected,
                                    Vehicle = reg.Vehicle,
                                    EntryDate = reg.EntryDate,
                                    DepartureDate = new DateTime(),
                                    Value = 0,
                                    Situation = ESituation.Open,
                                    bMonthlyPayer = bMonthlyPayerU
                                };

                                if (bMonthlyPayerU)
                                {
                                    registrationNew.DepartureDate = DateTime.Now;
                                    registrationNew.Value = 0.00;
                                }
                                else
                                {
                                    result = RegistrationBLL.CalculateValue(registrationNew, lPriceTable);
                                    if (!result.Success)
                                    {
                                        Console.WriteLine(result.Error + " (5s)");
                                        Thread.Sleep(5000);

                                        bContinueRU = false;
                                        bContinueRegister = false;
                                    }
                                    else
                                    {
                                        result.ResultObject ??= (DateTime.Now +"#"+ 0);

                                        #pragma warning disable CS8602
                                        string[] aReturn = Convert.ToString(result.ResultObject).Split("#");
                                        #pragma warning restore CS8602

                                        registrationNew.DepartureDate = Convert.ToDateTime(aReturn[0]);
                                        registrationNew.Value = Convert.ToDouble(aReturn[1]);

                                        bContinueRU = true;
                                    }                                    
                                }

                                if (bContinueRU)
                                {
                                    registrationNew.Vehicle ??= new();

                                    if (!bMonthlyPayerU)
                                        Console.WriteLine("DESEJA RETIRAR O VEÍCULO ("+ registrationNew.Vehicle.LicensePlate +", VALOR: "+
                                            registrationNew.Value.ToString("N2") + ") ? (S - SIM N - NÃO)");
                                    else
                                        Console.WriteLine("DESEJA RETIRAR O VEÍCULO (" + registrationNew.Vehicle.LicensePlate + 
                                            ", MENSALISTA) ? (S - SIM N - NÃO)");

                                    bContinueRegister = true;
                                    bInputRegister = true;
                                    sInputRegister = "";

                                    while (bInputRegister)
                                    {
                                        sInputRegister = Console.ReadLine();
                                        sInputRegister ??= "";

                                        if ((!sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) && 
                                            (!sInputRegister.Equals("N", StringComparison.CurrentCultureIgnoreCase)))
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA...");
                                            Console.WriteLine("DESEJA RETIRAR O VEÍCULO ("+ registrationNew.Vehicle.LicensePlate +") ? (S - SIM N - NÃO)");
                                        }
                                        else
                                        {
                                            if (sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) bContinueRegister = true;
                                            else bContinueRegister = false;
                                        
                                            bInputRegister = false;
                                        }
                                    }

                                    if (bContinueRegister)
                                    {
                                        registrationNew.Situation = ESituation.Closed;

                                        result = RegistrationBLL.Update(new() { User = reg.User, Vehicle = reg.Vehicle, EntryDate = reg.EntryDate,
                                            DepartureDate = new DateTime(), Value = 0 }, registrationNew, lRegistration, companySelected, isWindows);

                                        if (!result.Success)
                                        {
                                            Console.WriteLine(result.Error + " (5s)");
                                            Thread.Sleep(5000);
                                        }
                                        else
                                        {
                                            // Vacate the parking space.
                                            foreach (Registration regO in lRegistration)
                                            {
                                                regO.Vehicle ??= new();
                                                regO.Vehicle.VehicleType ??= new();

                                                foreach (VehicleType veh in lVehicleType)
                                                {
                                                    if (veh.Description == regO.Vehicle.VehicleType.Description)
                                                        veh.NumberOccupiedParkingSpaces--;
                                                }
                                            }

                                            Console.WriteLine("SAÍDA EFETUADA COM SUCESSO!!! (5s)");
                                            Thread.Sleep(5000);
                                        }
                                    }
                                }
                            }
                        }

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: LIST MONTHLY PAYER - ADMINISTRADOR ::..

                    case 27:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                               LISTA DE MENSALISTAS                                                 ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        iCount = 1;

                        foreach(MonthlyPayer mon in lMonthlyPayer)
                        {
                            mon.Vehicle ??= new();
                            mon.Vehicle.VehicleType ??= new();

                            if (iCount > 1) Console.WriteLine(" ");

                            iTotalCaracteres = 107;

                            if (mon.Vehicle.LicensePlate == null) mon.Vehicle.LicensePlate = "";
                            sDescription = mon.Vehicle.LicensePlate;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Placa: "+ sDescription + " ==");

                            iTotalCaracteres = 108;

                            mon.Name ??= "";
                            sDescription = mon.Name;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Nome: "+ sDescription + " ==");

                            iTotalCaracteres = 97;

                            if (mon.Vehicle.VehicleType.Description == null) mon.Vehicle.VehicleType.Description = "";
                            sDescription = mon.Vehicle.VehicleType.Description;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Tipo do veículo: "+ sDescription + " ==");

                            iTotalCaracteres = 92;

                            if (mon.Vehicle.Description == null) mon.Vehicle.Description = "";
                            sDescription = mon.Vehicle.Description;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Descrição do veículo: "+ sDescription + " ==");

                            iTotalCaracteres = 101;

                            sDescription = mon.EndDate.ToString("dd/MM/yyyy");
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Data Limite: "+ sDescription + " ==");

                            iTotalCaracteres = 107;

                            sDescription = mon.Value.ToString("N2");
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Valor: "+ sDescription + " ==");

                            iCount++;
                        }

                        Console.WriteLine("");
                        Console.WriteLine("PRESSIONE ENTER PARA RETORNAR");
                        Console.ReadLine();

                        iProcess = 5;

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                #region ..:: LIST REGISTRATION - ADMINISTRADOR ::..

                    case 28:

                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("==                                                   LISTA DE REGISTROS                                               ==");
                        Console.WriteLine("==                                                                                                                    ==");
                        Console.WriteLine("========================================================================================================================");

                        iCount = 1;

                        lRegistration = [.. lRegistration
                          .OrderBy(p => p.Situation)
                          .ThenBy(p => p.EntryDate)];

                        foreach (Registration reg in lRegistration)
                        {
                            reg.Vehicle ??= new();
                            reg.Vehicle.VehicleType ??= new();

                            if (iCount > 1) Console.WriteLine(" ");

                            iTotalCaracteres = 107;

                            reg.Vehicle.LicensePlate ??= "";
                            sDescription = reg.Vehicle.LicensePlate;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Placa: "+ sDescription + " ==");

                            iTotalCaracteres = 100;

                            sDescription = reg.EntryDate.ToString("dd/MM/yyyy");
                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Data Entrada: "+ sDescription + " ==");

                            if (reg.DepartureDate != new DateTime())
                            {
                                iTotalCaracteres = 102;

                                sDescription = reg.DepartureDate.ToString("dd/MM/yyyy");
                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== Data Saída: "+ sDescription + " ==");
                            }

                            if (reg.Value > 0)
                            {
                                iTotalCaracteres = 107;

                                sDescription = reg.Value.ToString("N2");
                                if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                Console.WriteLine("== Valor: "+ sDescription + " ==");
                            }
                            else
                            {
                                if (reg.Situation == ESituation.Closed)
                                {
                                    iTotalCaracteres = 107;

                                    sDescription = "MENSALISTA";
                                    if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                                    else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                                    Console.WriteLine("== Valor: "+ sDescription + " ==");
                                }
                            }

                            iTotalCaracteres = 97;

                            if (reg.Vehicle.VehicleType.Description == null) reg.Vehicle.VehicleType.Description = "";
                            sDescription = reg.Vehicle.VehicleType.Description;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Tipo do veículo: "+ sDescription + " ==");

                            iTotalCaracteres = 92;

                            reg.Vehicle.Description ??= "";
                            sDescription = reg.Vehicle.Description;

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Descrição do veículo: "+ sDescription + " ==");

                            iTotalCaracteres = 104;

                            if (reg.Situation == ESituation.Open) sDescription = "ESTACIONADO";
                            else sDescription = "RETIRADO";

                            if (sDescription.Length > iTotalCaracteres) sDescription = sDescription[..iTotalCaracteres];
                            else sDescription = sDescription.PadRight(iTotalCaracteres, ' ');

                            Console.WriteLine("== Situação: "+ sDescription + " ==");

                            iCount++;
                        }

                        Console.WriteLine("");
                        Console.WriteLine("PRESSIONE ENTER PARA RETORNAR");
                        Console.ReadLine();

                        iProcess = 5;

                        bContinue2 = false;
                        bOption = false;

                    break;

                #endregion

                default:

                    iProcess = 0;

                    companySelected = null;
                    userSelected = null;

                    Console.WriteLine("Processo inválido finalizado a aplicação!! (5s)");
                    Thread.Sleep(5000);

                    bOption = false;

                break;
            }
        }

        if (bOption)
        {
            Console.WriteLine("========================================================================================================================");
            Console.WriteLine(" ");
            Console.WriteLine("DIGITE A OPÇÃO DESEJADA:");

            string? sInput = Console.ReadLine();
            sInput ??= "";

            if (string.IsNullOrEmpty(sInput))
            {
                Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                Thread.Sleep(5000);
            }
            else
            {
                if (!Functions.IsInt(sInput))
                {
                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                    Thread.Sleep(5000);
                }
                else
                {
                    int iInput = int.Parse(sInput);

                    switch (iProcess)
                    {
                        #region ..:: SELECT COMPANY ::..

                            case 0:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 0;
                                }
                                else
                                {
                                    if (iInput <= lCompany.Count)
                                    {
                                        companySelected = lCompany[iInput - 1];

                                        result = UserBLL.Select(companySelected, isWindows);
                                        if (!result.Success) throw new Exception(result.Error);
                                        if (result.ResultObject != null) lUser = (List<User>)result.ResultObject;
                                        lUser ??= [];

                                        result = VehicleTypeBLL.Select(companySelected, isWindows);
                                        if (!result.Success) throw new Exception(result.Error);
                                        if (result.ResultObject != null) lVehicleType = (List<VehicleType>)result.ResultObject;
                                        lVehicleType ??= [];

                                        result = MonthlyPayerBLL.Select(companySelected, isWindows);
                                        if (!result.Success) throw new Exception(result.Error);
                                        if (result.ResultObject != null) lMonthlyPayer = (List<MonthlyPayer>)result.ResultObject;
                                        lMonthlyPayer ??= [];

                                        result = PriceTableBLL.Select(companySelected, isWindows);
                                        if (!result.Success) throw new Exception(result.Error);
                                        if (result.ResultObject != null) lPriceTable = (List<PriceTable>)result.ResultObject;
                                        lPriceTable ??= [];

                                        result = RegistrationBLL.Select(companySelected, isWindows);
                                        if (!result.Success) throw new Exception(result.Error);
                                        if (result.ResultObject != null) lRegistration = (List<Registration>)result.ResultObject;
                                        lRegistration ??= [];

                                        // Fills the occupied positions
                                        foreach (Registration reg in lRegistration) 
                                        {
                                            reg.Vehicle ??= new();
                                            reg.Vehicle.VehicleType ??= new();

                                            foreach (VehicleType veh in lVehicleType) 
                                            {
                                                if ((veh.Description == reg.Vehicle.VehicleType.Description) && (reg.Situation == ESituation.Open))
                                                    veh.NumberOccupiedParkingSpaces++;
                                            }
                                        }

                                        iProcess = 2;
                                    }
                                    else
                                    {
                                        if (iInput == (lCompany.Count + 1)) iInput = iProcess = 1;
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 0;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER COMPANY
                        case 1: break;

                        #region ..:: SELECT USER ::..

                            case 2:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 2;
                                }
                                else
                                {
                                    if (iInput <= lUser.Count)
                                    {
                                        userSelected = lUser[iInput - 1];
                                        iProcess = 4;
                                    }
                                    else
                                    {
                                        if (iInput == (lUser.Count + 1)) iProcess = 3;
                                        else
                                        {
                                            if (iInput == (lUser.Count + 2))
                                            {
                                                companySelected = null;
                                                iProcess = 0;
                                            }                                        
                                            else
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 2;
                                            }
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER USER
                        case 3: break;

                        // USER PASSWORD
                        case 4: break;

                        // ADMINISTRATOR
                        case 5: break;

                        #region ..:: REGISTER COMPANY - ADMINISTRATOR ::..

                            case 6:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 6;
                                    bContinue2 = false;
                                }
                                else
                                {
                                    if (iInput <= lCompany.Count)
                                    {
                                        companyEdit = lCompany[iInput - 1];
                                        iProcess = 7;
                                    }
                                    else
                                    {
                                        if (iInput == (lCompany.Count + 1))
                                        {
                                            iProcess = 8;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lCompany.Count + 2))
                                        {
                                            iProcess = 9;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lCompany.Count + 3))
                                        {
                                            iProcess = 5;
                                            bContinue2 = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 6;
                                            bContinue2 = false;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER COMPANY - EDIT - ADMINISTRATOR
                        case 7: break;

                        // REGISTER COMPANY - NEW - ADMINISTRATOR
                        case 8: break;

                        #region ..:: REGISTER COMPANY - DELETE - ADMINISTRATOR ::..

                            case 9:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 6;
                                }
                                else
                                {
                                    if (iInput <= lCompany.Count)
                                    {
                                        Company companyDelete = lCompany[iInput - 1];
                                        Console.WriteLine("DESEJA EXCLUIR A EMPRESA (" + companyDelete.Name + ") ? (S - SIM N - NÃO)");

                                        bContinueRegister = true;
                                        bInputRegister = true;
                                        sInputRegister = "";

                                        while (bInputRegister)
                                        {
                                            sInputRegister = Console.ReadLine();
                                            sInputRegister ??= "";

                                            if ((!sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) && 
                                                (!sInputRegister.Equals("N", StringComparison.CurrentCultureIgnoreCase)))
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA...");
                                                Console.WriteLine("DESEJA EXCLUIR A EMPRESA (" + companyDelete.Name + ") ? (S - SIM N - NÃO)");
                                            }
                                            else
                                            {
                                                if (sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) bContinueRegister = true;
                                                else
                                                {
                                                    iProcess = 6;
                                                    bContinueRegister = false;
                                                }

                                                bInputRegister = false;
                                            }
                                        }

                                        if (bContinueRegister)
                                        {
                                            result = CompanyBLL.Delete(companyDelete, lCompany, isWindows);

                                            if (!result.Success)
                                            {
                                                Console.WriteLine(result.Error + " (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 6;
                                            }
                                            else
                                            {
                                                Console.WriteLine("EMPRESA EXCLUÍDA COM SUCESSO!!! (5s)");
                                                Thread.Sleep(5000);

                                                companySelected ??= new();

                                                if (companyDelete.Identifier == companySelected.Identifier)
                                                {
                                                    companySelected = null;
                                                    userSelected = null;
                                                    iProcess = 0;
                                                }
                                                else iProcess = 6;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // RETURN
                                        if (iInput == (lCompany.Count + 1)) iProcess = 6;
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);
                                        }
                                    }
                                }

                            break;

                        #endregion

                        #region ..:: REGISTER USER - ADMINISTRATOR ::..

                            case 10:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 10;
                                    bContinue2 = false;
                                }
                                else
                                {
                                    if (iInput <= lUser.Count)
                                    {
                                        userEdit = lUser[iInput - 1];
                                        iProcess = 11;
                                    }
                                    else
                                    {
                                        if (iInput == (lUser.Count + 1))
                                        {
                                            iProcess = 12;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lUser.Count + 2))
                                        {
                                            iProcess = 13;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lUser.Count + 3))
                                        {
                                            iProcess = 5;
                                            bContinue2 = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 10;
                                            bContinue2 = false;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER USER - EDIT - ADMINISTRATOR
                        case 11: break;

                        // REGISTER USER - NEW - ADMINISTRATOR
                        case 12: break;

                        #region ..:: REGISTER USER - DELETE - ADMINISTRATOR ::..

                            case 13:

                                if (iInput <= lUser.Count)
                                {
                                    User userDelete = lUser[iInput - 1];

                                    bool bContinue = true;

                                    if (userDelete.Name == "ADMINISTRADOR")
                                    {
                                        Console.WriteLine("Não é permitido excluir o usuário (ADMINISTRADOR)!!! (5s)");
                                        Thread.Sleep(5000);

                                        iProcess = 10;
                                        bContinue = false;
                                    }

                                    if (bContinue)
                                    {
                                        Console.WriteLine("DESEJA EXCLUIR O USUÁRIO ("+ userDelete.Name +") ? (S - SIM N - NÃO)");

                                        bContinueRegister = true;
                                        bInputRegister = true;
                                        sInputRegister = "";

                                        while (bInputRegister)
                                        {
                                            sInputRegister = Console.ReadLine();
                                            sInputRegister ??= "";

                                            if ((!sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) && 
                                                (!sInputRegister.Equals("N", StringComparison.CurrentCultureIgnoreCase)))
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA...");
                                                Console.WriteLine("DESEJA EXCLUIR O USUÁRIO (" + userDelete.Name + ") ? (S - SIM N - NÃO)");
                                            }
                                            else
                                            {
                                                if (sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) bContinueRegister = true;
                                                else
                                                {
                                                    iProcess = 10;
                                                    bContinueRegister = false;
                                                }
                                        
                                                bInputRegister = false;
                                            }
                                        }

                                        if (bContinueRegister)
                                        {
                                            result = UserBLL.Delete(userDelete, lUser, companySelected, isWindows);

                                            if (!result.Success)
                                            {
                                                Console.WriteLine(result.Error + " (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 10;
                                            }
                                            else
                                            {
                                                Console.WriteLine("USUÁRIO EXCLUÍDO COM SUCESSO!!! (5s)");
                                                Thread.Sleep(5000);

                                                userSelected ??= new();

                                                if (userDelete.Identifier == userSelected.Identifier)
                                                {
                                                    companySelected = null;
                                                    userSelected = null;
                                                    iProcess = 0;
                                                }
                                                else iProcess = 10;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // RETURN
                                    if (iInput == (lUser.Count + 1)) iProcess = 6;
                                    else
                                    {
                                        Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                        Thread.Sleep(5000);
                                    }
                                }

                            break;

                        #endregion

                        #region ..:: REGISTER VEHICLE TYPE - ADMINISTRATOR ::..

                            case 14:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 14;
                                    bContinue2 = false;
                                }
                                else
                                {
                                    if (iInput <= lVehicleType.Count)
                                    {
                                        vehicleTypeEdit = lVehicleType[iInput - 1];
                                        iProcess = 15;
                                    }
                                    else
                                    {
                                        if (iInput == (lVehicleType.Count + 1))
                                        {
                                            iProcess = 16;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lVehicleType.Count + 2))
                                        {
                                            iProcess = 17;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lVehicleType.Count + 3))
                                        {
                                            iProcess = 5;
                                            bContinue2 = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 14;
                                            bContinue2 = false;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER VEHICLE TYPE - EDIT - ADMINISTRATOR
                        case 15: break;

                        // REGISTER VEHICLE TYPE - NEW - ADMINISTRATOR
                        case 16: break;

                        #region ..:: REGISTER VEHICLE TYPE - DELETE - ADMINISTRATOR ::..

                            case 17:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 14;
                                }
                                else
                                {
                                    if (iInput <= lVehicleType.Count)
                                    {
                                        VehicleType vehicleTypeDelete = lVehicleType[iInput - 1];

                                        Console.WriteLine("DESEJA EXCLUIR O TIPO DO VEÍCULO (" + vehicleTypeDelete.Description + ") ? (S - SIM N - NÃO)");

                                        bContinueRegister = true;
                                        bInputRegister = true;
                                        sInputRegister = "";

                                        while (bInputRegister)
                                        {
                                            sInputRegister = Console.ReadLine();
                                            sInputRegister ??= "";

                                            if ((!sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) && 
                                                (!sInputRegister.Equals("N", StringComparison.CurrentCultureIgnoreCase)))
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA...");
                                                Console.WriteLine("DESEJA EXCLUIR O TIPO DO VEÍCULO (" + vehicleTypeDelete.Description + ") ? (S - SIM N - NÃO)");
                                            }
                                            else
                                            {
                                                if (sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) bContinueRegister = true;
                                                else
                                                {
                                                    iProcess = 14;
                                                    bContinueRegister = false;
                                                }

                                                bInputRegister = false;
                                            }
                                        }

                                        if (bContinueRegister)
                                        {
                                            result = VehicleTypeBLL.Delete(vehicleTypeDelete, lVehicleType, companySelected, isWindows);

                                            if (!result.Success)
                                            {
                                                Console.WriteLine(result.Error + " (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 14;
                                            }
                                            else
                                            {
                                                Console.WriteLine("TIPO DO VEÍCULO EXCLUÍDO COM SUCESSO!!! (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 14;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // RETURN
                                        if (iInput == (lVehicleType.Count + 1)) iProcess = 14;
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 14;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        #region ..:: REGISTER PRICE TABLE - ADMINISTRATOR ::..

                            case 18:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 18;
                                    bContinue2 = false;
                                }
                                else
                                {
                                    if (iInput <= lPriceTable.Count)
                                    {
                                        priceTableEdit = lPriceTable[iInput - 1];
                                        iProcess = 19;
                                    }
                                    else
                                    {
                                        if (iInput == (lPriceTable.Count + 1))
                                        {
                                            iProcess = 20;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lPriceTable.Count + 2))
                                        {
                                            iProcess = 21;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == (lPriceTable.Count + 3))
                                        {
                                            iProcess = 5;
                                            bContinue2 = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 18;
                                            bContinue2 = false;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER PRICE TABLE - EDIT - ADMINISTRATOR
                        case 19: break;

                        // REGISTER PRICE TABLE - NEW - ADMINISTRATOR
                        case 20: break;

                        #region ..:: REGISTER PRICE TABLE - DELETE - ADMINISTRATOR ::..

                            case 21:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 18;
                                }
                                else
                                {
                                    if (iInput <= lPriceTable.Count)
                                    {
                                        PriceTable priceTableDelete = lPriceTable[iInput - 1];
                                        priceTableDelete.VehicleType ??= new();

                                        Console.WriteLine("DESEJA EXCLUIR A TABELA DE PREÇO (" + priceTableDelete.VehicleType.Description + "," + priceTableDelete.Minutes + ") ? (S - SIM N - NÃO)");

                                        bContinueRegister = true;
                                        bInputRegister = true;
                                        sInputRegister = "";

                                        while (bInputRegister)
                                        {
                                            sInputRegister = Console.ReadLine();
                                            sInputRegister ??= "";

                                            if ((!sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) && 
                                                (!sInputRegister.Equals("N", StringComparison.CurrentCultureIgnoreCase)))
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA...");
                                                Console.WriteLine("DESEJA EXCLUIR A TABELA DE PREÇO (" + priceTableDelete.VehicleType.Description + "," + priceTableDelete.Minutes + ") ? (S - SIM N - NÃO)");
                                            }
                                            else
                                            {
                                                if (sInputRegister.Equals("S", StringComparison.CurrentCultureIgnoreCase)) bContinueRegister = true;
                                                else
                                                {
                                                    iProcess = 18;
                                                    bContinueRegister = false;
                                                }

                                                bInputRegister = false;
                                            }
                                        }

                                        if (bContinueRegister)
                                        {
                                            result = PriceTableBLL.Delete(priceTableDelete, lPriceTable, companySelected, isWindows);

                                            if (!result.Success)
                                            {
                                                Console.WriteLine(result.Error + " (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 18;
                                            }
                                            else
                                            {
                                                Console.WriteLine("TABELA DE PREÇO EXCLUÍDA COM SUCESSO!!! (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 18;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // RETURN
                                        if (iInput == (lPriceTable.Count + 1)) iProcess = 18;
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 18;
                                        }
                                    }
                                }

                            break;

                        #endregion

                        #region ..:: REGISTER MONTHLY PAYER - ADMINISTRATOR ::..

                            case 22:

                                if (iInput == 0)
                                {
                                    Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                    Thread.Sleep(5000);

                                    iProcess = 22;
                                    bContinue2 = false;
                                }
                                else
                                {
                                    if (lMonthlyPayer.Count == 0)
                                    {
                                        if (iInput == 1)
                                        {
                                            iProcess = 24;
                                            bContinue2 = false;
                                        }
                                        else if (iInput == 2)
                                        {
                                            iProcess = 5;
                                            bContinue2 = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                            Thread.Sleep(5000);

                                            iProcess = 22;
                                            bContinue2 = false;
                                        }
                                    }
                                    else
                                    {
                                        if (iInput <= lMonthlyPayer.Count)
                                        {
                                            monthlyPayerEdit = lMonthlyPayer[iInput - 1];
                                            iProcess = 23;
                                        }
                                        else
                                        {
                                            if (iInput == (lMonthlyPayer.Count + 1))
                                            {
                                                iProcess = 24;
                                                bContinue2 = false;
                                            }
                                            else if (iInput == (lMonthlyPayer.Count + 2))
                                            {
                                                iProcess = 5;
                                                bContinue2 = false;
                                            }
                                            else
                                            {
                                                Console.WriteLine("OPÇÃO INVÁLIDA... (5s)");
                                                Thread.Sleep(5000);

                                                iProcess = 22;
                                                bContinue2 = false;
                                            }
                                        }
                                    }
                                }

                            break;

                        #endregion

                        // REGISTER MONTHLY PAYER - EDIT - ADMINISTRATOR
                        case 23: break;

                        // REGISTER MONTHLY PAYER - NEW - ADMINISTRATOR
                        case 24: break;

                        // REGISTER REGISTRATION - ADMINISTRATOR
                        case 25: break;

                        // REGISTER REGISTRATION - USER
                        case 26: break;

                        // LIST MONTHLY PAYER
                        case 27: break;

                        // LIST REGISTRATION
                        case 28: break;
                    }
                }
            }
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine("Finalizado aplicação.... Motivo: "+ ex.Message + " (5s)");
    Thread.Sleep(5000);
    Environment.Exit(1);
}