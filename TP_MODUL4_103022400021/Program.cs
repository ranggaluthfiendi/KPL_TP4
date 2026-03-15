class KodePos
{
    string[] kelurahan = {
        "Batununggal",
        "Kujangsari",
        "Mengger",
        "Wates",
        "Cijaura",
        "Jatisari",
        "Margasari",
        "Sekejati",
        "Kebonwaru",
        "Maleer"
    };

    int[] kodePos = {
        40266,
        40287,
        40267,
        40256,
        40287,
        40286,
        40286,
        40286,
        40272,
        40274
    };

    public int getKodePos(string namaKelurahan)
    {
        for (int i = 0; i < kelurahan.Length; i++)
        {
            if (kelurahan[i].ToLower() == namaKelurahan.ToLower())
            {
                return kodePos[i];
            }
        }

        return -1;
    }
}

class DoorMachine
{
    private string state;

    public DoorMachine()
    {
        state = "Terkunci";
        Console.WriteLine("Pintu terkunci");
    }

    public void BukaPintu()
    {
        if (state == "Terkunci")
        {
            state = "Terbuka";
            Console.WriteLine("Pintu tidak terkunci");
        }
        else if (state == "Terbuka")
        {
            Console.WriteLine("Pintu tidak terkunci");
        }
    }

    public void KunciPintu()
    {
        if (state == "Terbuka")
        {
            state = "Terkunci";
            Console.WriteLine("Pintu terkunci");
        }
        else if (state == "Terkunci")
        {
            Console.WriteLine("Pintu terkunci");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        KodePos kp = new KodePos();
        DoorMachine door = new DoorMachine();

        door.BukaPintu();
        door.BukaPintu();
        door.KunciPintu();
        door.KunciPintu();

        Console.Write("Masukkan Kelurahan: ");
        string kel = Console.ReadLine();

        int hasil = kp.getKodePos(kel);

        if (hasil != -1)
        {
            Console.WriteLine("Kode Pos: " + hasil);
        }
        else
        {
            Console.WriteLine("Kelurahan tidak ditemukan");
        }
        
    }
}