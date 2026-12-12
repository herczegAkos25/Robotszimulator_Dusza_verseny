using Robotszimulator.Beolvasas;

namespace Robotszimulator.Core
{
    public enum BeszurasMod
    {
        Utana,
        Belsejebe,
        ElseAgba,
        Elotte
    }

    public class BlokkProgram
    {
        private class Nyitott
        {
            public Blokk Blokk { get; }
            public int Behuzas { get; }

            public Nyitott(Blokk blokk, int behuzas)
            {
                Blokk = blokk;
                Behuzas = behuzas;
            }
        }

        public List<Blokk> Gyokerek { get; } = new();

        public List<Sor> Sorok()
        {
            return Blokk.ProgramSorok(Gyokerek);
        }

        public string Szoveg()
        {
            return Blokk.ProgramSzoveg(Gyokerek);
        }

        public static List<Sor> SzovegSorok(string szoveg)
        {
            var sorok = new List<Sor>();
            foreach (string nyers in szoveg.Split('\n'))
            {
                string sor = nyers.TrimEnd('\r');
                if (!string.IsNullOrWhiteSpace(sor))
                {
                    sorok.Add(Sor.Parse(sor));
                }
            }
            return sorok;
        }

        public static BlokkProgram Feldolgoz(string szoveg)
        {
            return Feldolgoz(SzovegSorok(szoveg));
        }

        public static BlokkProgram Feldolgoz(IEnumerable<Sor> sorok)
        {
            var program = new BlokkProgram();
            var verem = new List<Nyitott>();
            int sorszam = 0;

            foreach (Sor sor in sorok)
            {
                sorszam++;
                try
                {
                    SorFeldolgozas(program, verem, sor);
                }
                catch (ArgumentException hiba)
                {
                    throw new FormatException(sorszam + ". sor: " + hiba.Message);
                }
                catch (InvalidOperationException hiba)
                {
                    throw new FormatException(sorszam + ". sor: " + hiba.Message);
                }
            }

            return program;
        }

        public List<BlokkSor> Lapit()
        {
            var kimenet = new List<BlokkSor>();
            foreach (Blokk blokk in Gyokerek)
            {
                Lapit(blokk, 1, kimenet);
            }
            return kimenet;
        }

        public void Beszur(Blokk uj, BlokkSor? kijelolt, BeszurasMod mod)
        {
            if (kijelolt == null)
            {
                Gyokerek.Add(uj);
                return;
            }

            Blokk cel = kijelolt.Blokk;

            switch (mod)
            {
                case BeszurasMod.Utana:
                    if (kijelolt.ElseSor)
                    {
                        cel.Hozzaad(uj, true, 0);
                    }
                    else if (cel.Szulo == null)
                    {
                        Gyokerek.Insert(Gyokerek.IndexOf(cel) + 1, uj);
                    }
                    else
                    {
                        List<Blokk> testverek = Testverek(cel);
                        cel.Szulo.Hozzaad(uj, cel.ElseAgban, testverek.IndexOf(cel) + 1);
                    }
                    break;

                case BeszurasMod.Belsejebe:
                    if (kijelolt.ElseSor || !cel.Vezerlo)
                    {
                        throw new InvalidOperationException("A belsejébe csak if vagy while blokkot lehet beszúrni.");
                    }
                    cel.Hozzaad(uj);
                    break;

                case BeszurasMod.Elotte:
                    if (kijelolt.ElseSor)
                    {
                        throw new InvalidOperationException("Az else sor elé nem lehet beszúrni, használd az else ágába beszúrást.");
                    }
                    if (cel.Szulo == null)
                    {
                        Gyokerek.Insert(Gyokerek.IndexOf(cel), uj);
                    }
                    else
                    {
                        List<Blokk> testverek = Testverek(cel);
                        cel.Szulo.Hozzaad(uj, cel.ElseAgban, testverek.IndexOf(cel));
                    }
                    break;

                default:
                    if (kijelolt.ElseSor || cel.Tipus != BlokkTipus.If)
                    {
                        throw new InvalidOperationException("Else ága csak az if blokknak lehet.");
                    }
                    cel.Hozzaad(uj, true);
                    break;
            }
        }

        public bool Torol(Blokk blokk)
        {
            if (blokk.Szulo != null)
            {
                return blokk.Szulo.Eltavolit(blokk);
            }
            return Gyokerek.Remove(blokk);
        }

        public bool ElseTorlese(Blokk ifBlokk)
        {
            if (ifBlokk.Tipus != BlokkTipus.If || !ifBlokk.VanElse)
            {
                return false;
            }

            foreach (Blokk gyerek in ifBlokk.ElseGyerekek.ToList())
            {
                ifBlokk.Eltavolit(gyerek);
            }
            ifBlokk.VanElse = false;
            return true;
        }

        public bool Mozgat(Blokk blokk, int irany)
        {
            List<Blokk> lista = Testverek(blokk);
            int index = lista.IndexOf(blokk);
            int uj = index + irany;
            if (index < 0 || uj < 0 || uj >= lista.Count)
            {
                return false;
            }

            lista.RemoveAt(index);
            lista.Insert(uj, blokk);
            return true;
        }

        public bool BeleMozgat(Blokk blokk)
        {
            List<Blokk> lista = Testverek(blokk);
            int index = lista.IndexOf(blokk);
            if (index < 0) return false;

            Blokk? cel = null;
            int beszurasIndex = 0;
            if (index > 0 && lista[index - 1].Vezerlo)
            {
                cel = lista[index - 1];
                beszurasIndex = cel.Gyerekek.Count;
            }
            else if (index + 1 < lista.Count && lista[index + 1].Vezerlo)
            {
                cel = lista[index + 1];
            }
            if (cel == null) return false;

            Blokk? szulo = blokk.Szulo;
            bool elseAgban = blokk.ElseAgban;
            Kivesz(blokk);

            if (!cel.BeszurhatoBelsejebe(blokk))
            {
                Visszarak(blokk, szulo, elseAgban, index);
                return false;
            }

            cel.Hozzaad(blokk, false, beszurasIndex);
            return true;
        }

        public bool KiMozgat(Blokk blokk)
        {
            Blokk? szulo = blokk.Szulo;
            if (szulo == null) return false;

            int szuloIndex = Testverek(szulo).IndexOf(szulo);
            Blokk? nagyszulo = szulo.Szulo;
            bool szuloElseAgban = szulo.ElseAgban;

            szulo.Eltavolit(blokk);

            if (nagyszulo == null)
            {
                Gyokerek.Insert(szuloIndex + 1, blokk);
            }
            else
            {
                nagyszulo.Hozzaad(blokk, szuloElseAgban, szuloIndex + 1);
            }
            return true;
        }

        private void Kivesz(Blokk blokk)
        {
            if (blokk.Szulo == null)
            {
                Gyokerek.Remove(blokk);
            }
            else
            {
                blokk.Szulo.Eltavolit(blokk);
            }
        }

        private void Visszarak(Blokk blokk, Blokk? szulo, bool elseAgban, int index)
        {
            if (szulo == null)
            {
                Gyokerek.Insert(index, blokk);
            }
            else
            {
                szulo.Hozzaad(blokk, elseAgban, index);
            }
        }

        public string? Hiba()
        {
            foreach (BlokkSor sor in Lapit())
            {
                if (sor.ElseSor && sor.Blokk.ElseGyerekek.Count == 0)
                {
                    return "A(z) " + sor.Sorszam + ". sorban lévő else ág üres.";
                }
                if (!sor.ElseSor && sor.Blokk.Vezerlo && sor.Blokk.Gyerekek.Count == 0)
                {
                    return "A(z) " + sor.Sorszam + ". sorban lévő " + sor.Blokk.Tipus.ToString().ToLower() + " blokk üres.";
                }
            }
            return null;
        }

        private List<Blokk> Testverek(Blokk blokk)
        {
            if (blokk.Szulo == null)
            {
                return Gyokerek;
            }
            return blokk.ElseAgban ? blokk.Szulo.ElseGyerekek : blokk.Szulo.Gyerekek;
        }

        private static void Lapit(Blokk blokk, int szint, List<BlokkSor> kimenet)
        {
            kimenet.Add(new BlokkSor(kimenet.Count + 1, blokk, false, szint));
            foreach (Blokk gyerek in blokk.Gyerekek)
            {
                Lapit(gyerek, szint + 1, kimenet);
            }

            if (blokk.Tipus == BlokkTipus.If && blokk.VanElse)
            {
                kimenet.Add(new BlokkSor(kimenet.Count + 1, blokk, true, szint));
                foreach (Blokk gyerek in blokk.ElseGyerekek)
                {
                    Lapit(gyerek, szint + 1, kimenet);
                }
            }
        }

        private static void SorFeldolgozas(BlokkProgram program, List<Nyitott> verem, Sor sor)
        {
            string[] szavak = sor.szavak;

            if (szavak[0] == "else")
            {
                if (szavak.Length != 1)
                {
                    throw new InvalidOperationException("Az else sorban nem állhat más.");
                }

                while (verem.Count > 0 && sor.szokoz < verem[verem.Count - 1].Behuzas)
                {
                    verem.RemoveAt(verem.Count - 1);
                }

                if (verem.Count == 0 || verem[verem.Count - 1].Behuzas != sor.szokoz
                    || verem[verem.Count - 1].Blokk.Tipus != BlokkTipus.If || verem[verem.Count - 1].Blokk.VanElse)
                {
                    throw new InvalidOperationException("Az else nem tartozik egyetlen if blokkhoz sem.");
                }

                verem[verem.Count - 1].Blokk.VanElse = true;
                return;
            }

            while (verem.Count > 0 && sor.szokoz <= verem[verem.Count - 1].Behuzas)
            {
                verem.RemoveAt(verem.Count - 1);
            }

            Blokk uj = UjBlokk(szavak);
            if (verem.Count == 0)
            {
                program.Gyokerek.Add(uj);
            }
            else
            {
                Blokk szulo = verem[verem.Count - 1].Blokk;
                szulo.Hozzaad(uj, szulo.VanElse);
            }

            if (uj.Vezerlo)
            {
                verem.Add(new Nyitott(uj, sor.szokoz));
            }
        }

        private static Blokk ParameterNelkuli(string[] szavak, int darab, BlokkTipus tipus, string hibaUzenet, string masodikSzo = "")
        {
            if (szavak.Length != darab || (darab == 2 && szavak[1] != masodikSzo))
            {
                throw new InvalidOperationException(hibaUzenet);
            }
            return new Blokk(tipus);
        }

        private static Blokk UjBlokk(string[] szavak)
        {
            switch (szavak[0])
            {
                case "set":
                    if (szavak.Length < 4 || szavak[2] != "to")
                    {
                        throw new InvalidOperationException("A set utasítás alakja: set név to érték.");
                    }
                    return new Blokk(BlokkTipus.Set, new[] { szavak[1] }.Concat(szavak.Skip(3)).ToArray());

                case "step":
                    if (szavak.Length != 3 || szavak[1] != "forward")
                    {
                        throw new InvalidOperationException("A step utasítás alakja: step forward n.");
                    }
                    return new Blokk(BlokkTipus.StepForward, szavak[2]);

                case "turn":
                    if (szavak.Length != 3 || szavak[1] != "by")
                    {
                        throw new InvalidOperationException("A turn utasítás alakja: turn by n.");
                    }
                    return new Blokk(BlokkTipus.TurnBy, szavak[2]);

                case "mine":
                    if (szavak.Length != 2 || szavak[1] != "here")
                    {
                        throw new InvalidOperationException("A mine utasítás alakja: mine here.");
                    }
                    return new Blokk(BlokkTipus.MineHere);

                case "print":
                    if (szavak.Length != 2)
                    {
                        throw new InvalidOperationException("A print utasítás alakja: print érték.");
                    }
                    return new Blokk(BlokkTipus.Print, szavak[1]);

                case "drill":
                    return ParameterNelkuli(szavak, 1, BlokkTipus.Drill, "A drill utasítás alakja: drill.");

                case "support":
                    return ParameterNelkuli(szavak, 2, BlokkTipus.SupportHere, "A support utasítás alakja: support here.", "here");

                case "unsupport":
                    return ParameterNelkuli(szavak, 2, BlokkTipus.UnsupportHere, "Az unsupport utasítás alakja: unsupport here.", "here");

                case "place":
                    return ParameterNelkuli(szavak, 2, BlokkTipus.PlaceCharger, "A place utasítás alakja: place charger.", "charger");

                case "remove":
                    return ParameterNelkuli(szavak, 2, BlokkTipus.RemoveCharger, "A remove utasítás alakja: remove charger.", "charger");

                case "charge":
                    return ParameterNelkuli(szavak, 1, BlokkTipus.Charge, "A charge utasítás alakja: charge.");

                case "buy":
                    return ParameterNelkuli(szavak, 2, BlokkTipus.BuyDrill, "A buy utasítás alakja: buy drill.", "drill");

                case "list":
                    if (szavak.Length != 3)
                    {
                        throw new InvalidOperationException("A list utasítás alakja: list név típus.");
                    }
                    return new Blokk(BlokkTipus.ListDecl, szavak[1], szavak[2]);

                case "push":
                    if (szavak.Length != 3)
                    {
                        throw new InvalidOperationException("A push utasítás alakja: push lista érték.");
                    }
                    return new Blokk(BlokkTipus.Push, szavak[1], szavak[2]);

                case "put":
                    if (szavak.Length != 4)
                    {
                        throw new InvalidOperationException("A put utasítás alakja: put lista index érték.");
                    }
                    return new Blokk(BlokkTipus.Put, szavak[1], szavak[2], szavak[3]);

                case "delete":
                    if (szavak.Length != 3)
                    {
                        throw new InvalidOperationException("A delete utasítás alakja: delete lista index.");
                    }
                    return new Blokk(BlokkTipus.Delete, szavak[1], szavak[2]);

                case "if":
                case "while":
                    if (szavak.Length != 2)
                    {
                        throw new InvalidOperationException("Az " + szavak[0] + " után pontosan egy feltétel állhat.");
                    }
                    return new Blokk(szavak[0] == "if" ? BlokkTipus.If : BlokkTipus.While, szavak[1]);
                case "break":


                default:
                    throw new InvalidOperationException("Ismeretlen utasítás: " + szavak[0]);
            }
        }
    }
}
