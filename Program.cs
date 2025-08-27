using net45.Utility;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Net.Sockets;
using System.Text;

namespace net5
{
    class Program
    {
        static void Main(string[] args)
        {
            var strPlaintext = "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"; //明文
            string strCipherText; //密文


            var sm4 = new SM4Utils();
            sm4.SecretKey = "9893977C87834AD396A6E"; //密钥
            sm4.IsHexString = false; //是否为十六进制字符串


            var strPlaintext2 = sm4.DecryptECB(strPlaintext);
            Console.WriteLine(strPlaintext2);
            Console.WriteLine("------------------------------------");
            var strPlaintext3= sm4.EncryptECB(strPlaintext2);
            Console.WriteLine(strPlaintext3== strPlaintext);


            Console.ReadLine();
        }
        static void Main2(string[] args)
        {
            byte[] md = new byte[32];
            byte[] msg1 = Encoding.Default.GetBytes("ererfeiisgod");
            SM3Digest sm3 = new SM3Digest();
            sm3.BlockUpdate(msg1, 0, msg1.Length);
            sm3.DoFinal(md, 0);
            System.String s = new UTF8Encoding().GetString(Hex.Encode(md));
            System.Console.Out.WriteLine(s.ToUpper());

            Console.ReadLine();
        }
    }
}
