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