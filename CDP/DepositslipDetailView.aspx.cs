using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Net;

public partial class DepositslipDetailView : System.Web.UI.Page
{

    static string dailyrunstopid = "";
    static string depositslipno = "";
    static string Clientcode = "";
    static string cdpid = "";
    static int Billcustomerid = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd.";
        if (!IsPostBack)
        {

            denaminationDetailtr.Attributes.Add("style", "display:none");
            modifiedDetailtr.Attributes.Add("style", "display:none");
            Depositphototr.Attributes.Add("style", "display:show");
            snorkelDetailtr.Attributes.Add("style", "display:none");


            dailyrunstopid = Convert.ToString(Request.QueryString["dailyrunstopid"]);
            depositslipno = Convert.ToString(Request.QueryString["depositslipno"]);
            cdpid = Convert.ToString(Request.QueryString["cdpid"]);

            Billcustomerid = Convert.ToInt32(Request.QueryString["Billcustomerid"]);
            Clientcode = Convert.ToString(Request.QueryString["Clientcode"]);
            bindphoto();
        }
    }

    private void bindphoto()
    {
        DataTable ds = new DataTable();
        DataTable ds1 = new DataTable();

        DataTable ds3 = new DataTable();

        ds = GetData(string.Format("sp_showPhoto '{0}',{1},'{2}','{3}'", depositslipno, Billcustomerid, dailyrunstopid, Clientcode));

        //Bindinding Distinct Header Detail .....       
        var list = (from t in ds.AsEnumerable() select t).Take(1);

        ds3 = list.CopyToDataTable();
        dlBurialPhoto.DataSource = ds3;
        dlBurialPhoto.DataBind();

        try
        {
            //Bindinding Dep Slip Photo .....
            BindDepSlipPhotoDL(ds);

            //Bindinding Seal Photo ..... 
            BindSealPhotoDL(ds);

            //Bindinding Scratch card Photo ..... 
            BindScratchCardPhotoDL(ds);

        }
        catch { }

    }

    public void BindScratchCardPhotoDL(DataTable ds)
    {
        DataTable ds3 = new DataTable();

        try
        {
            var Scratccard = ds.AsEnumerable().Where(x => x.Field<string>("phototype") == "Scratch Card");
            ds3 = Scratccard.CopyToDataTable();
        }
        catch { }

        dlScratchCard.DataSource = ds3;
        dlScratchCard.DataBind();
    }

    public void BindDepSlipPhotoDL(DataTable ds)
    {
        DataTable ds1 = new DataTable();

        try
        {
            var filter = ds.AsEnumerable().Where(x => x.Field<string>("phototype") == "Deposit Slip");
            ds1 = filter.CopyToDataTable();
        }
        catch { }

        dlDepSlipPhoto.DataSource = ds1;
        dlDepSlipPhoto.DataBind();
    }

    public void BindSealPhotoDL(DataTable ds)
    {
        DataTable ds2 = new DataTable();

        try
        {
            var Seal = ds.AsEnumerable().Where(x => x.Field<string>("phototype") == "Seal");
            ds2 = Seal.CopyToDataTable();
        }
        catch { }

        dlSealPhoto.DataSource = ds2;
        dlSealPhoto.DataBind();
               
    }

    private static DataTable GetData(string query)
    {

        string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(constr))
        {

            using (SqlCommand cmd = new SqlCommand())
            {

                cmd.CommandText = query;

                using (SqlDataAdapter sda = new SqlDataAdapter())
                {

                    cmd.Connection = con;

                    sda.SelectCommand = cmd;

                    using (DataSet ds = new DataSet())
                    {

                        DataTable dt = new DataTable();

                        sda.Fill(dt);

                        return dt;

                    }

                }

            }

        }

    }
   
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (RadioButtonList1.SelectedValue == "1")
        {

            bindphoto();
            denaminationDetailtr.Attributes.Add("style", "display:none");

            modifiedDetailtr.Attributes.Add("style", "display:none");
            snorkelDetailtr.Attributes.Add("style", "display:none");
            Depositphototr.Attributes.Add("style", "display:show");



        }
        else if (RadioButtonList1.SelectedValue == "2")
        {
            BindmodifiedDetail();
            denaminationDetailtr.Attributes.Add("style", "display:none");
            modifiedDetailtr.Attributes.Add("style", "display:show");
            Depositphototr.Attributes.Add("style", "display:none");
            snorkelDetailtr.Attributes.Add("style", "display:none");


        }
        else if (RadioButtonList1.SelectedValue == "3")
        {
            //BindDenominationDetails();

            SetDenominationvalues();
            denaminationDetailtr.Attributes.Add("style", "display:show");
            modifiedDetailtr.Attributes.Add("style", "display:none");
            Depositphototr.Attributes.Add("style", "display:none");
            snorkelDetailtr.Attributes.Add("style", "display:none");

        }
        else
        {

            BindSnorkelDetail();

            denaminationDetailtr.Attributes.Add("style", "display:none");
            modifiedDetailtr.Attributes.Add("style", "display:none");
            Depositphototr.Attributes.Add("style", "display:none");
            snorkelDetailtr.Attributes.Add("style", "display:show");


        }
    }

    private void BindSnorkelDetail()
    {
        DataTable ds = new DataTable();
        ds = GetData(string.Format("SP_GETSnorkelDetails '{0}',{1},'{2}'", depositslipno, Billcustomerid, dailyrunstopid));
        gvSnorkelDetail.DataSource = ds;
        gvSnorkelDetail.DataBind();
    }

    private void SetDenominationvalues()
    {
        DataTable Dspickupdetails = new DataTable();
        Dspickupdetails = GetData(string.Format("SP_GetDenominationDetail '{0}'", cdpid));

        if (Dspickupdetails.Rows.Count > 0)
        {

            txtSealno_PickupNB.Text = Dspickupdetails.Rows[0]["sealno"].ToString();
            txtDepSlipNo_PickupNB.Text = Dspickupdetails.Rows[0]["depslipno"].ToString();
            decimal picupamount = Convert.ToDecimal(Dspickupdetails.Rows[0]["DetailPickupAmount"]);
            DepositTotalAmount.Text = picupamount.ToString("0.00");

            //notes
            string txt2000R = txtTwoThousandRupee.Text = Dspickupdetails.Rows[0]["Detail2000_Note"].ToString();
            string txt1000R = txtThousandRupee.Text = Dspickupdetails.Rows[0]["Detail1000_Note"].ToString();
            string txt500R = txtFiveHundredRupee.Text = Dspickupdetails.Rows[0]["Detail500_Note"].ToString();
            string txt100R = txtHundredRupee.Text = Dspickupdetails.Rows[0]["Detail100_Note"].ToString();
            string txt50R = txtFiftyRupee.Text = Dspickupdetails.Rows[0]["Detail50_Note"].ToString();

            string txt20R = txtTwentyRupee.Text = Dspickupdetails.Rows[0]["Detail20_Note"].ToString();
            string txt10R = txtTenRupee.Text = Dspickupdetails.Rows[0]["Detail10_Note"].ToString();
            string txt5R = txtFiveRupee.Text = Dspickupdetails.Rows[0]["Detail5_Note"].ToString();
            string txt2R = txtTwoRupee.Text = Dspickupdetails.Rows[0]["Detail2_Note"].ToString();
            string txt1R = txtOneRupee.Text = Dspickupdetails.Rows[0]["Detail1_Note"].ToString();

            string totnote = txtTotalNotes.Text = (Convert.ToInt32(txt2000R) + Convert.ToInt32(txt1000R) + Convert.ToInt32(txt500R) + Convert.ToInt32(txt100R) +
                                                                       Convert.ToInt32(txt50R) + Convert.ToInt32(txt20R) + Convert.ToInt32(txt10R) +
                                                                       Convert.ToInt32(txt5R) + Convert.ToInt32(txt2R) + Convert.ToInt32(txt1R)).ToString();



            // physical Note 
            string txt2000R_P = txtTwoThousandRupee_P.Text = Dspickupdetails.Rows[0]["Detail2000_Note_Phy"].ToString();
            string txt1000R_P = txtThousandRupee_P.Text = Dspickupdetails.Rows[0]["Detail1000_Note_Phy"].ToString();
            string txt500R_P = txtFiveHundredRupee_P.Text = Dspickupdetails.Rows[0]["Detail500_Note_Phy"].ToString();
            string txt100R_P = txtHundredRupee_P.Text = Dspickupdetails.Rows[0]["Detail100_Note_Phy"].ToString();
            string txt50R_P = txtFiftyRupee_P.Text = Dspickupdetails.Rows[0]["Detail50_Note_Phy"].ToString();
            string txt20R_P = txtTwentyRupee_P.Text = Dspickupdetails.Rows[0]["Detail20_Note_Phy"].ToString();
            string txt10R_P = txtTenRupee_P.Text = Dspickupdetails.Rows[0]["Detail10_Note_Phy"].ToString();
            string txt5R_P = txtFiveRupee_P.Text = Dspickupdetails.Rows[0]["Detail5_Note_Phy"].ToString();
            string txt2R_P = txtTwoRupee_P.Text = Dspickupdetails.Rows[0]["Detail2_Note_Phy"].ToString();
            string txt1R_P = txtOneRupee_P.Text = Dspickupdetails.Rows[0]["Detail1_Note_Phy"].ToString();

            // total number of Physical note
            txtTotalNotes_P.Text = (Convert.ToInt32(txt2000R_P) + Convert.ToInt32(txt1000R_P) + Convert.ToInt32(txt500R_P) + Convert.ToInt32(txt100R_P) +
                                                                    Convert.ToInt32(txt50R_P) + Convert.ToInt32(txt20R_P) + Convert.ToInt32(txt10R_P) +
                                                                    Convert.ToInt32(txt5R_P) + Convert.ToInt32(txt2R_P) + Convert.ToInt32(txt1R_P)).ToString();


            // Total Physical Note Amount
            string phy_tot_note_amt = txtTotalNoteAmt_P.Text = (Convert.ToInt32(txt2000R_P) * 2000 + Convert.ToInt32(txt1000R_P) * 1000 + Convert.ToInt32(txt500R_P) * 500 + Convert.ToInt32(txt100R_P) * 100 +
                                                                    Convert.ToInt32(txt50R_P) * 50 + Convert.ToInt32(txt20R_P) * 20 + Convert.ToInt32(txt10R_P) * 10 +
                                                                    Convert.ToInt32(txt5R_P) * 5 + Convert.ToInt32(txt2R_P) * 2 + Convert.ToInt32(txt1R_P) * 1).ToString();

            // coins
            string txt10C = txt10Coin.Text = Dspickupdetails.Rows[0]["Detail10_Coin"].ToString();
            string txt5C = txt5Coin.Text = Dspickupdetails.Rows[0]["Detail5_Coin"].ToString();
            string txt2C = txt2Coin.Text = Dspickupdetails.Rows[0]["Detail2_Coin"].ToString();
            string txt1C = txt1Coin.Text = Dspickupdetails.Rows[0]["Detail1_Coin"].ToString();
            string txt50Paisaa = txt50paisa.Text = Dspickupdetails.Rows[0]["Detail050_Coin"].ToString();
            string txt25paisaa = txt25paisa.Text = Dspickupdetails.Rows[0]["Detail25_Coin"].ToString();
            string txt20paisaa = txt20paisa.Text = Dspickupdetails.Rows[0]["Detail020_Coin"].ToString();
            string txt10paisaa = txt10paisa.Text = Dspickupdetails.Rows[0]["Detail010_Coin"].ToString();
            string txt5paisaa = txt5paisa.Text = Dspickupdetails.Rows[0]["Detail005_Coin"].ToString();
            string txt1paisaa = txt1Paisa.Text = Dspickupdetails.Rows[0]["Detail001_Coin"].ToString();

            // Total Number of Coins
            string totCoins = txtTotalCoins.Text = (Convert.ToInt32(txt10C) + Convert.ToInt32(txt5C) + Convert.ToInt32(txt2C) +
                                                                     Convert.ToInt32(txt1C) + Convert.ToInt32(txt50Paisaa) + Convert.ToInt32(txt25paisaa) +
                                                                     Convert.ToInt32(txt20paisaa) + Convert.ToInt32(txt10paisaa) + Convert.ToInt32(txt5paisaa) +
                                                                     Convert.ToInt32(txt1paisaa)).ToString();

            // physical Coin
            string txt10C_P = txt10Coin_P.Text = Dspickupdetails.Rows[0]["Detail10_Coin_Phy"].ToString();
            string txt5C_P = txt5Coin_P.Text = Dspickupdetails.Rows[0]["Detail5_Coin_Phy"].ToString();
            string txt2C_P = txt2Coin_P.Text = Dspickupdetails.Rows[0]["Detail2_Coin_Phy"].ToString();
            string txt1C_P = txt1Coin_P.Text = Dspickupdetails.Rows[0]["Detail1_Coin_Phy"].ToString();
            string txt50Paisa_P = txt50paisa_P.Text = Dspickupdetails.Rows[0]["Detail050_Coin_Phy"].ToString();
            string txt25Paisa_P = txt25paisa_P.Text = Dspickupdetails.Rows[0]["Detail25_Coin_Phy"].ToString();
            string txt20Paisa_P = txt20paisa_P.Text = Dspickupdetails.Rows[0]["Detail020_Coin_Phy"].ToString();
            string txt10Paisa_P = txt10paisa_P.Text = Dspickupdetails.Rows[0]["Detail010_Coin_Phy"].ToString();
            string txt5Paisa_P = txt5paisa_P.Text = Dspickupdetails.Rows[0]["Detail005_Coin_Phy"].ToString();
            string txt1paisa_P = txt1Paisa_P.Text = Dspickupdetails.Rows[0]["Detail001_Coin_Phy"].ToString();

            // Total Number of Coins in physical
            txtTotalCoins_P.Text = (Convert.ToInt32(txt10C_P) + Convert.ToInt32(txt5C_P) + Convert.ToInt32(txt2C_P) +
                                                                            Convert.ToInt32(txt1C_P) + Convert.ToInt32(txt50Paisa_P) + Convert.ToInt32(txt25Paisa_P) +
                                                                            Convert.ToInt32(txt20Paisa_P) + Convert.ToInt32(txt10Paisa_P) + Convert.ToInt32(txt5Paisa_P) +
                                                                            Convert.ToInt32(txt1paisa_P)).ToString();
            // Total Physical Coins Amount
            string phy_tot_coin_amt = txtTotalCoinAmt_P.Text = (Convert.ToInt32(txt10C_P) * 10 + Convert.ToInt32(txt5C_P) * 5 + Convert.ToInt32(txt2C_P) * 2 +
                                                                     Convert.ToInt32(txt1C_P) * 1 + Convert.ToDecimal(Convert.ToDecimal(txt50Paisa_P) * 50) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt25Paisa_P) * 25) / 100 +
                                                                     Convert.ToDecimal(Convert.ToDecimal(txt20Paisa_P) * 20) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt10Paisa_P) * 10) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt5Paisa_P) * 5) / 100 +
                                                                     Convert.ToDecimal(Convert.ToDecimal(txt1paisa_P) * 1) / 100).ToString();




            // Calculation of Notes 
            string _2000R = lblTwoThousandRupee.Text = (Convert.ToInt64(Dspickupdetails.Rows[0]["Detail2000_Note"]) * 2000).ToString();
            string _1000R = lblThousandRupee.Text = (Convert.ToInt64(Dspickupdetails.Rows[0]["Detail1000_Note"]) * 1000).ToString();
            string _500R = lblFiveHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail500_Note"]) * 500).ToString();
            string _100R = lblHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail100_Note"]) * 100).ToString();
            string _50R = lblFiftyRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail50_Note"]) * 50).ToString();
            string _20R = lblTwentyRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail20_Note"]) * 20).ToString();
            string _10R = lblTenRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail10_Note"]) * 10).ToString();
            string _5R = lblFiveRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail5_Note"]) * 5).ToString();
            string _2R = lblTwoRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail2_Note"]) * 2).ToString();
            string _1R = lblOneRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1_Note"]) * 1).ToString();
            // Total Note Amount
            txtTotalNoteAmt.Text = (Convert.ToInt64(_2000R) + Convert.ToInt64(_1000R) + Convert.ToInt32(_500R) + Convert.ToInt32(_100R) +
                                                                    Convert.ToInt32(_50R) + Convert.ToInt32(_20R) + Convert.ToInt32(_10R) +
                                                                    Convert.ToInt32(_5R) + Convert.ToInt32(_2R) +
                                                                    Convert.ToInt32(_1R)).ToString();




            // Calculation of Coins

            string _10C = lbl10Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail10_Coin"]) * 10).ToString();
            string _5C = lbl5Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail5_Coin"]) * 5).ToString();
            string _2C = lbl2Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail2_Coin"]) * 2).ToString();
            string _1C = lbl1Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1_Coin"]) * 1).ToString();
            string _50paisa = lbl50paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Rows[0]["Detail050_Coin"]) * 50) / 100).ToString();
            string _25paisa = lbl25paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Rows[0]["Detail25_Coin"]) * 25) / 100).ToString();
            string _20paisa = lbl20paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Rows[0]["Detail020_Coin"]) * 20) / 100).ToString();
            string _10paisa = lbl10paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Rows[0]["Detail010_Coin"]) * 10) / 100).ToString();
            string _5paisa = lbl5paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Rows[0]["Detail005_Coin"]) * 5) / 100).ToString();
            string _1paisa = lbl1Paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Rows[0]["Detail001_Coin"]) * 1) / 100).ToString();

            txtTotalCoinAmt.Text = (Convert.ToInt32(_10C) + Convert.ToInt32(_5C) + Convert.ToInt32(_2C) +
                                                                   Convert.ToInt32(_1C) + Convert.ToDecimal(_50paisa) + Convert.ToDecimal(_25paisa) +
                                                                   Convert.ToDecimal(_20paisa) + Convert.ToDecimal(_10paisa) + Convert.ToDecimal(_5paisa) +
                                                                   Convert.ToDecimal(_1paisa)).ToString();

            //NotesDiffrence 
            string diff1000 = diffThousandRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1000_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1000_Note"])).ToString();
            string diff500 = diffFiveHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail500_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail500_Note"])).ToString();
            string diff100 = diffHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail100_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail100_Note"])).ToString();
            string diff50 = diffFiftyRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail50_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail50_Note"])).ToString();
            string diff20 = diffTwentyRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail20_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail20_Note"])).ToString();
            string diff10 = diffTenRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail10_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail10_Note"])).ToString();
            string diff5 = diffFiveRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail5_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail5_Note"])).ToString();
            string diff2 = diffTwoRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail2_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail2_Note"])).ToString();
            string diff1 = diffOneRupee.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1_Note"])).ToString();

            // Total Note pieces Difference
            TotalNotesPieces_Diff.Text = (Convert.ToInt32(diff1000) + Convert.ToInt32(diff500) + Convert.ToInt32(diff100) +
                                                                  Convert.ToInt32(diff50) + Convert.ToInt32(diff20) + Convert.ToInt32(diff10) +
                                                                  Convert.ToInt32(diff5) + Convert.ToInt32(diff2) + Convert.ToInt32(diff1)).ToString();
            TotalAmountDifference.Text = ((Convert.ToInt32(diff1000) * 1000) + (Convert.ToInt32(diff500) * 500) + (Convert.ToInt32(diff100) * 100) +
                                                                  (Convert.ToInt32(diff50) * 50) + (Convert.ToInt32(diff20) * 20) + (Convert.ToInt32(diff10) * 10) +
                                                                  (Convert.ToInt32(diff5) * 5) + (Convert.ToInt32(diff2) * 2) + (Convert.ToInt32(diff1) * 1)).ToString();

            // CoinDifference
            string diff10C = diff10Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail10_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail10_Coin"])).ToString();
            string diff5C = diff5Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail5_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail5_Coin"])).ToString();
            string diff2C = diff2Coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail2_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail2_Coin"])).ToString();
            string diff1C = diff1coin.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail1_Coin"])).ToString();
            string diff50Paisa = diff50paisa.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail050_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail050_Coin"])).ToString();
            string diff25Paisa = diff25paisa.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail25_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail25_Coin"])).ToString();
            string diff20Paisa = diff20paisa.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail020_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail020_Coin"])).ToString();
            string diff10Paisa = diff10paisa.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail010_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail010_Coin"])).ToString();
            string diff5Paisa = diff5paisa.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail005_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail005_Coin"])).ToString();
            string diff1paisa = diff1Paisa.Text = (Convert.ToInt32(Dspickupdetails.Rows[0]["Detail001_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Rows[0]["Detail001_Coin"])).ToString();
            //Total Coin piece diff
            TotalCoinsPieces_Diff.Text = (Convert.ToInt32(diff10C) + Convert.ToInt32(diff5C) + Convert.ToInt32(diff2C) +
                                                                   Convert.ToInt32(diff1C) + Convert.ToDecimal(diff50Paisa) + Convert.ToDecimal(diff25Paisa) +
                                                                   Convert.ToDecimal(diff20Paisa) + Convert.ToDecimal(diff10Paisa) + Convert.ToDecimal(diff5Paisa) + Convert.ToDecimal(diff1paisa)).ToString();
            // Total Coins amt diff
            TotalCoinsamountdifference.Text = (Convert.ToInt32(diff10C) * 10 + Convert.ToInt32(diff5C) * 5 + Convert.ToInt32(diff2C) * 2 +
                                                                    Convert.ToInt32(diff1C) * 1 + Convert.ToDecimal(Convert.ToDecimal(diff50Paisa) * 50) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff25Paisa) * 25) / 100 +
                                                                    Convert.ToDecimal(Convert.ToDecimal(diff20Paisa) * 20) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff10Paisa) * 10) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff5Paisa) * 5) / 100 +
                                                                    Convert.ToDecimal(Convert.ToDecimal(diff1paisa) * 1) / 100).ToString();

            // Tot. Physical amt   
            PhysicalTotalAmount.Text = (Convert.ToInt32(phy_tot_note_amt) + Convert.ToDecimal(phy_tot_coin_amt)).ToString();
            // Total note  
            lblTotalNotes.Text = Convert.ToInt32(totnote).ToString();
            // TotalCoins
            lblTotalCoins.Text = Convert.ToInt32(totCoins).ToString();


            lblShortage.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";
        }

    }

    private void BindDenominationDetails()
    {
        //DataTable ds = new DataTable();
        //ds = GetData(string.Format("SP_GetDenominationDetail '{0}'", cdpid));

        //gvDenominationData.DataSource = ds;
        //gvDenominationData.DataBind();


    }

    private void BindmodifiedDetail()
    {


        DataTable ds = new DataTable();
        ds = GetData(string.Format("SP_GetModifiedDetail '{0}'", dailyrunstopid));

        gvmodifieddata.DataSource = ds;
        gvmodifieddata.DataBind();
    }

    protected void gvDenominationData_RowCreated(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {

            //GridView HeaderGrid = (GridView)sender;

            //GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //TableCell HeaderCell = new TableCell();

            //HeaderCell.Text = "";

            //HeaderCell.ColumnSpan = 1;
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;

            //HeaderGridRow.Cells.Add(HeaderCell);



            //HeaderCell = new TableCell();

            //HeaderCell.Text = "Notes";

            //HeaderCell.ColumnSpan = 10;
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            //HeaderCell.Font.Bold = true;

            //HeaderGridRow.Cells.Add(HeaderCell);



            //HeaderCell = new TableCell();

            //HeaderCell.Text = "Coins";

            //HeaderCell.ColumnSpan = 10;
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;

            //HeaderCell.Font.Bold = true;
            //HeaderGridRow.Cells.Add(HeaderCell);


            //HeaderCell = new TableCell();

            //HeaderCell.Text = "";

            //HeaderCell.ColumnSpan = 1;
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;


            //HeaderGridRow.Cells.Add(HeaderCell);



            //gvDenominationData.Controls[0].Controls.AddAt(0, HeaderGridRow);



        }
    }

    protected void LinkButton3_Click(object sender, EventArgs e)
    {
        LinkButton btn = (LinkButton)sender;
        GridViewRow row = (GridViewRow)btn.NamingContainer;
        int i = Convert.ToInt32(row.RowIndex);

        string snorkelfilename = Convert.ToString(((Label)gvSnorkelDetail.Rows[i].FindControl("snorkelfilename")).Text);


        string filepath = "http://10.195.20.125/Archieve/";

        filepath = filepath + snorkelfilename;

        //byte[] Content= File.ReadAllBytes(filepath);


        Response.ClearContent();
        Response.ContentType = "application/csv";

        //Response.AddHeader("content-disposition", "attachment; filename=" + snorkelfilename + "");

        //Response.BufferOutput = true; ;
        ////Response.OutputStream.Write(Content, 0, Content.Length);
        ////Response.End();

        //byte[] data = req.DownloadData(filepath);
        //Response.Write(data);
        //Response.End();


        Response.Redirect(filepath);

    }
}