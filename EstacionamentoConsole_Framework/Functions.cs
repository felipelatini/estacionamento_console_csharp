using EstacionamentoConsole_Class;
using System.ComponentModel.Design;
using System.Text.RegularExpressions;

namespace EstacionamentoConsole_Framework
{
    public class Functions
    {
        public static bool CNPJ(string sCNPJ)
        {
            int[] multiplicador1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] multiplicador2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int soma;
            int resto;
            string digito;
            string tempCnpj;

            sCNPJ = sCNPJ.Trim();
            sCNPJ = sCNPJ.Replace(".", "").Replace("-", "").Replace("/", "");

            if (sCNPJ.Length != 14) return false;
            tempCnpj = sCNPJ[..12];
            soma = 0;
            for (int i = 0; i < 12; i++) soma += int.Parse(tempCnpj[i].ToString()) * multiplicador1[i];

            resto = (soma % 11);
            if (resto < 2) resto = 0;
            else resto = 11 - resto;

            digito = resto.ToString();
            tempCnpj += digito;
            soma = 0;
            for (int i = 0; i < 13; i++) soma += int.Parse(tempCnpj[i].ToString()) * multiplicador2[i];

            resto = (soma % 11);
            if (resto < 2) resto = 0;
            else resto = 11 - resto;

            digito += resto.ToString();
            return sCNPJ.EndsWith(digito);
        }

        public static bool CPF(string sCPF)
        {
            int[] multiplicador1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] multiplicador2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];
            string tempCpf;
            string digito;
            int soma;
            int resto;

            sCPF = sCPF.Trim();
            sCPF = sCPF.Replace(".", "").Replace("-", "");

            if (sCPF.Length != 11)
                return false;

            tempCpf = sCPF[..9];
            soma = 0;
            for (int i = 0; i < 9; i++) soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            resto = soma % 11;
            if (resto < 2) resto = 0;
            else resto = 11 - resto;

            digito = resto.ToString();
            tempCpf += digito;

            soma = 0;
            for (int i = 0; i < 10; i++) soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            if (resto < 2) resto = 0;
            else resto = 11 - resto;

            digito += resto.ToString();

            return sCPF.EndsWith(digito);
        }

        public static bool FileOpen(string sPath)
        {
            try
            {
                using (FileStream stream = new(sPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
                { return false; }
            }
            catch (IOException) { return true; }
            catch (UnauthorizedAccessException) { return true; }
        }

        public static bool IsInt(string sString)
        {
            try
            {
                if (string.IsNullOrEmpty(sString)) return false;
                else
                {
                    foreach (char s in sString) { int i = int.Parse(s.ToString()); }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static Result IsWindows()
        {
            #region ..:: Declaration ::..

                Result result = new();

                bool bWindows = true;

            #endregion

            try
            {
                if (!OperatingSystem.IsWindows()) bWindows = false;

                result.Success = true;
                result.ResultObject = bWindows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Error = "Não foi possível verificar o sistema operacional. Motivo: " + ex.Message;
            }

            return result;
        }

        public static string RemoveSpecialCharacter(string str)
        {
            /** Troca os caracteres acentuados por não acentuados **/
            string[] accents = ["ç", "Ç", "á", "é", "í", "ó", "ú", "ý", "Á", "É", "Í", "Ó", "Ú", "Ý", "à", "è", "ì", "ò", "ù", "À", "È", "Ì", "Ò", "Ù", "ã", "õ", "ñ", "ä", "ë", "ï", "ö", "ü", "ÿ", "Ä", "Ë", "Ï", "Ö", "Ü", "Ã", "Õ", "Ñ", "â", "ê", "î", "ô", "û", "Â", "Ê", "Î", "Ô", "Û"];
            string[] withoutAccent = ["c", "C", "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "Y", "a", "e", "i", "o", "u", "A", "E", "I", "O", "U", "a", "o", "n", "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "A", "O", "N", "a", "e", "i", "o", "u", "A", "E", "I", "O", "U"];

            for (int i = 0; i < accents.Length; i++)
            {
                str = str.Replace(accents[i], withoutAccent[i]);
            }
            /** Troca os caracteres especiais da string por "" **/
            string[] specialCharacters = ["¹", "²", "³", "£", "¢", "¬", "º", "¨", "\"", "'", ".", ",", "-", ":", "(", ")", "ª", "|", "\\\\", "°", "_", "@", "#", "!", "$", "%", "&", "*", ";", "/", "<", ">", "?","[", "]", "{", "}", "=", "+", "§" ,"´", "`", "^", "~"];

            for (int i = 0; i < specialCharacters.Length; i++)
            {
                str = str.Replace(specialCharacters[i], "");
            }

            /** Troca os caracteres especiais da string por " " **/
            str = Regex.Replace(str, @"[^\w\.@-]", " ", RegexOptions.None, TimeSpan.FromSeconds(1.5));
            return str.Trim();
        }
    }
}
