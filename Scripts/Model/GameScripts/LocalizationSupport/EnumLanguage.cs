using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class ChatContentObj
    {
        public byte[] content;
        public string roleName;
    }
    public enum EnumGameLanguage
    {
        Auto,
        SChinese,
        TChinese,
        English
    }
    public enum RoleSex
    {
        [EnumLabel("女")]
        Female,
        [EnumLabel("男")]
        Male,
    }
}
