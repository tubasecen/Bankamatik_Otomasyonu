using System.ComponentModel;
using System.ComponentModel.Design;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("**********BANKAMATİK**********");

            int bakıye = 25000;
            string sıfre = "TS56";
            int hak = 3;


            Console.WriteLine("KARTLI İŞLEM : 1");
            Console.WriteLine("KARTSIZ İŞLEM : 2");

            Console.WriteLine("SEÇİMİNİZ : ");
            int secım = Convert.ToInt32(Console.ReadLine());

            if (secım == 1)
            {
            Giriş:

                Console.WriteLine(" ŞİFREYİ GİRİNİZ , 3 HAKKINIZ BULUNMAKTADIR: ");
                string pass = Console.ReadLine();
                hak--;

                if (pass == sıfre)
                {
                    Console.WriteLine("TEBRİKLER! GİRİŞ BAŞARILI , ANA MENÜYE YÖNLENDİRİLİYORSUNUZ...");
                    goto anaMenu;
                anaMenu:

                    Console.WriteLine("*****ANA MENÜ*****");
                    Console.WriteLine("1) PARA ÇEKME");
                    Console.WriteLine("2)PARA YATIRMA");
                    Console.WriteLine("3)PARA TRANSFERLERİ");
                    Console.WriteLine("4)EĞİTİM ÖDEMELERİ");
                    Console.WriteLine("5) ÖDEMELER");
                    Console.WriteLine("6)BİLGİ GÜNCELLEME");
                    Console.WriteLine("SEÇİMİNİZ:");
                    int sec = Convert.ToInt32(Console.ReadLine());

                    if (sec == 1)
                    {
                        Console.WriteLine("1)PARA ÇEKME İŞLEMİ SEÇİLDİ.");
                    }
                    else if (sec == 2)
                    {
                        Console.WriteLine("2)PARA YATIRMA İŞLEMİ SEÇİLDİ.");
                    }
                    else if (sec == 3)
                    {
                        Console.WriteLine("3)PARA TRANSFERLERİ İŞLEMİ SEÇİLDİ.");
                    }
                    else if (sec == 4)
                    {
                        Console.WriteLine("4)EĞİTİM ÖDEMELERİ İŞLEMİ SEÇİLDİ.");
                    }
                    else if (sec == 5)
                    {
                        Console.WriteLine("5)ÖDEMELER İŞLEMİ SEÇİLDİ.");
                    }
                    else if (sec == 6)
                    {
                        Console.WriteLine("6)BİLGİ GÜNCELLEME İŞLEMİ SEÇİLDİ.");
                    }
                    int bakiye = 25000;
                    Console.WriteLine("1)KREDİ KARTINA YATIR");
                    Console.WriteLine("2)KENDİ HESABINA YATIR");
                    Console.WriteLine("9) ANA MENÜYE DÖN");
                    Console.WriteLine("0) ÇIKIŞ");
                    Console.WriteLine("SEÇİMİNİZ:");

                    int secım2 = Convert.ToInt32(Console.ReadLine());

                    if (secım == 1)
                    {
                        Console.WriteLine(" LÜTFEN 16 HANELİ KREDİ KARTI NUMARANIZI GİRİNİZ:");
                        string kartNo = Console.ReadLine();


                        if (kartNo.Length >= 16)
                        {
                            Console.WriteLine("YATIRMAK İSTEDİĞİNİZ TUTARI GİRİNİZ:");
                            int tutar = Convert.ToInt32(Console.ReadLine());

                            if (tutar > 0 && tutar <= bakiye)
                            {
                                bakiye -= tutar;
                                Console.WriteLine("PARA ÇEKİLDİ. YENİ BAKİYE:" + bakiye);
                            }
                            else
                            {
                                Console.WriteLine("YETERSİZ BAKİYE!");
                            }
                            goto anaMenu;
                        }
                        else if (secım == 2)
                        {
                            Console.WriteLine("YATIRILACAK MİKTARI GİRİNİZ:");
                            int yatirilan = int.Parse(Console.ReadLine());
                            bakiye += yatirilan;
                            Console.WriteLine("PARA YATIRILDI. YENİ BAKİYE:" + bakiye);
                            goto anaMenu;
                        }
                        else if (secım == 3)
                        {
                            Console.WriteLine("BAKİYENİZ:" + bakiye + "TL");
                            goto anaMenu;
                        }
                        else if (secım == 0)
                        {
                            Console.WriteLine("SİSTEMDEN ÇIKILIYOR...");
                            goto anaMenu;
                        }
                        else
                        {
                            Console.WriteLine("11 HANELİ KART NUMARASINI GİRİNİZ:");
                        }
                    }
                    else if (secım == 2)
                    {
                        Console.WriteLine("YATIRILACAk MİKTARI GİRİNİZ:");
                        int yatirilan = int.Parse(Console.ReadLine());
                        bakiye += yatirilan;
                        Console.WriteLine("HESABINIZA" + yatirilan + "TL YATIRILDI.");
                        Console.WriteLine("YENİ BAKİYE:" + bakıye + "TL");
                    }
                    else
                    {
                        Console.WriteLine("GEÇERSİZ SEÇİM!");
                    }
                }

                else if (secım == 3)
                {
                    Console.WriteLine("****PARA TRANSFERİ****");
                    Console.WriteLine("1) BAŞKA HESABA EFT");
                    Console.WriteLine("1) BAŞKA HESABA HAVALE");
                    Console.WriteLine("SEÇİMİNİZ:");
                    int transferSecım = int.Parse(Console.ReadLine());

                    if (transferSecım == 1)
                    {
                        Console.WriteLine("EFT NUMARASINI GİRİNİZ:");
                        int eftNo = Convert.ToInt32(Console.ReadLine());
                    }


                    else if (secım == 4)
                    {
                        Console.WriteLine("1) EFT");
                        Console.WriteLine("2) HAVALE");
                        Console.Write("Seçiminiz: ");
                        int transferSecimi = Convert.ToInt32(Console.ReadLine());

                        if (transferSecimi == 1)
                        {
                            Console.Write("IBAN girin (TR ile başlamalı): ");
                            string iban = Console.ReadLine();

                            if (iban.StartsWith("TR") && iban.Length == 26)
                            {
                                Console.Write("Göndermek istediğiniz miktarı girin: ");
                                int miktar = Convert.ToInt32(Console.ReadLine());

                                if (miktar > 0 && miktar <= bakıye)
                                {
                                    bakıye -= miktar;
                                    Console.WriteLine("EFT işlemi başarılı. Kalan bakiye: " + bakıye + " TL");
                                }
                                else
                                {
                                    Console.WriteLine("Yetersiz bakiye.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Geçersiz IBAN.");
                            }
                        }
                        else if (transferSecimi == 2)
                        {
                            Console.Write("11 haneli hesap numarasını girin: ");
                            string hesapNo = Console.ReadLine();

                            if (hesapNo.Length == 11)
                            {
                                Console.Write("Göndermek istediğiniz miktarı girin: ");
                                int miktar = Convert.ToInt32(Console.ReadLine());

                                if (miktar > 0 && miktar <= bakıye)
                                {
                                    bakıye -= miktar;
                                    Console.WriteLine("Havale işlemi başarılı. Kalan bakiye: " + bakıye + " TL");
                                }
                                else
                                {
                                    Console.WriteLine("Yetersiz bakiye.");
                                }



                            }
                        }















                    }















                }

                else if (hak > 0)
                {
                    Console.WriteLine("HATA! LUTFEN GİRİŞ BİLGİLERİNİZİ KONTROL EDİNİZ...");
                    goto Giriş;
                }
                else
                {
                    Console.WriteLine("YANLIŞ ŞİFRE! KARTINIZ BLOKE OLDU...");
                    Console.WriteLine("LÜTFEN BANKAYLA İLETİŞİME GEÇİNİZ...");
                    Console.WriteLine("KAPATMAK İÇİN BİR TUŞA BASIN...");
                    Console.ReadKey();
                    Environment.Exit(0);
                }
















            }

        }
    }
}