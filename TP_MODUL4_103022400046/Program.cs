using System;

// BAG 1
public enum Kelurahan
{
    Batununggal, Kujangsari, Mengger, Wates, Cijaura,
    Jatisari, Margasari, Sekejati, Kebonwaru, Maleer
}

public class KodePos
{
    public static int getKodePos(Kelurahan kelurahan)
    {
        // Array ini adalah "tabel" pencariannya
        int[] tableKodePos = {
            40266, // Batununggal
            40287, // Kujangsari
            40267, // Mengger
            40256, // Wates
            40287, // Cijaura
            40286, // Jatisari
            40286, // Margasari
            40286, // Sekejati
            40272, // Kebonwaru
            40274  // Maleer
        };

        return tableKodePos[(int)kelurahan];
    }
}

// BAG 2
public class DoorMachine
{
    public enum State { Terkunci, Terbuka };

    private State currentState;

    public DoorMachine()
    {
        currentState = State.Terkunci;
        Console.WriteLine("Pintu terkunci");
    }

    public void BukaPintu()
    {
        currentState = State.Terbuka;
        Console.WriteLine("Pintu tidak terkunci");
    }

    public void KunciPintu()
    {
        currentState = State.Terkunci;
        Console.WriteLine("Pintu terkunci");
    }
}

// BAG 3
public class Program
{
    public static void Main(string[] args)
    {
        // Simulasi Bagian C
        Console.WriteLine("=== IMPLEMENTASI KODE POS ===");
        Kelurahan kelurahan1 = Kelurahan.Batununggal;
        Console.WriteLine("Kode Pos " + kelurahan1 + " adalah " + KodePos.getKodePos(kelurahan1));

        Kelurahan kelurahan2 = Kelurahan.Maleer;
        Console.WriteLine("Kode Pos " + kelurahan2 + " adalah " + KodePos.getKodePos(kelurahan2));

        // Simulasi Bagian E
        Console.WriteLine("\n=== IMPLEMENTASI DOOR MACHINE ===");
        DoorMachine pintu = new DoorMachine();
        pintu.BukaPintu();
        pintu.BukaPintu();
        pintu.KunciPintu();
        pintu.KunciPintu();
    }
}