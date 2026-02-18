using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlugDatenVerwaltung
{
    internal class DatabaseModell
    {
        private string kennung = "bbm3h23akl";
        private string password = "4KGAeNtNyaAV";
        private OracleConnection con;
        private OracleCommand cmd;


        public DatabaseModell()
        {
            con = new OracleConnection("Data Source=dbserver2.bg.bib.de:1521/ora10.bg.bib.de;User ID=" + kennung + ";Password=" + password);
            con.Open();
            String s = "ServerVersion: " + con.ServerVersion + "\rDataSource: " + con.DataSource;

            Console.WriteLine("Connection Erfolgreich!");
            //Console.WriteLine(s);
            con.Close();
        }

        //Aufgabe 1 neue Kunden erfassen und in DB speichern
        public void NeueKunden(
           string kdnr, string vorname, string nachname,
           string plz, string ort, string strasse,
           string tel, char gesch, char raucher)
        {
            cmd = new OracleCommand();
            cmd.Connection = con;

            try
            {
                con.Open();
                cmd.Transaction = con.BeginTransaction();

                cmd.CommandText =
                    @"INSERT INTO f_kunde
              (kdnr, vorname, nachname, plz, ort, strasse, telefon, geschlecht, raucher)
              VALUES
              (:kdnr, :vorname, :nachname, :plz, :ort, :strasse, :telefon, :geschlecht, :raucher)";

                cmd.Parameters.Add(":kdnr", kdnr);
                cmd.Parameters.Add(":vorname", vorname);
                cmd.Parameters.Add(":nachname", nachname);
                cmd.Parameters.Add(":plz", plz);
                cmd.Parameters.Add(":ort", ort);
                cmd.Parameters.Add(":strasse", strasse);
                cmd.Parameters.Add(":telefon", tel);
                cmd.Parameters.Add(":geschlecht", gesch);
                cmd.Parameters.Add(":raucher", raucher);

                int ergebnis = cmd.ExecuteNonQuery();

                if (ergebnis > 0)
                    cmd.Transaction.Commit();
                else
                    cmd.Transaction.Rollback();

                Console.WriteLine("Ergebnis: " + ergebnis);
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();
                Console.WriteLine("Fehler: " + ex.Message);
            }
            finally
            {
                con.Close();
                cmd.Dispose();
            }
        }

        //Aufgabe 2 neues Piloten Gehalt 
        public void PassagiereDesFluges(string id, float newGehalt)
        {
            using (OracleCommand cmd = new OracleCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "SELECT gehalt FROM f_pilot WHERE persnr =" + id;
                con.Open();
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        if(dr.GetFloat(0) >= newGehalt)
                        {
                            throw new Exception("Gehalt kann nicht erhöht werden!");
                        } else
                        {
                            cmd.Transaction = con.BeginTransaction();
                            cmd.CommandText = "UPDATE f_pilot SET gehalt = :gehalt WHERE persnr = :pid";
                            cmd.Parameters.Add(":gehalt", newGehalt);
                            cmd.Parameters.Add(":pid", id);

                            int ergebnis = cmd.ExecuteNonQuery();

                            if (ergebnis > 0)
                                cmd.Transaction.Commit();
                            else
                                cmd.Transaction.Rollback();

                            Console.WriteLine("Gehalt erfolgreich erhöht!");
                        }
                    }
                }
                con.Close();
            }
        }

        public void useGehaltProcedure(string id, float neuG, float grenze)
        {
            using (OracleCommand cmd = new OracleCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "PilotGehaltAdd";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("pilotid", OracleDbType.Char).Value = id;
                cmd.Parameters.Add("neuerGehalt", OracleDbType.Long).Value = neuG;
                cmd.Parameters.Add("gehaltGrenze", OracleDbType.Long).Value = grenze;

                try
                {
                    con.Open();
                    int ergebnis = cmd.ExecuteNonQuery();

                    if(ergebnis > 0)
                    {
                        Console.WriteLine("Gehalt erfolgreich erhöht!");
                    }
                    else
                    {
                        Console.WriteLine("Gehalt konnte nicht verändert werden");
                    }
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("Exception: {0}", ex.ToString());
                }
                con.Close();
            }
        }
    }
}

/*PROZEDUR IN SQL DEVELOPER
 
create or replace PROCEDURE PilotGehaltAdd(
                pilotid IN f_Pilot.persnr%type,
                neuerGehalt IN float,
                gehaltGrenze IN float
)
IS
    gehaltjz float;
BEGIN
    SELECT gehalt INTO gehaltjz FROM f_pilot WHERE persnr = pilotid;

    IF gehaltjz <= gehaltGrenze AND neuerGehalt > gehaltjz THEN
        UPDATE f_Pilot SET gehalt = neuerGehalt WHERE persnr = pilotid;
    ELSE
        dbms_output.put_line('Gehalt kann nicht verändert werden');
    END IF;
END;
 */
