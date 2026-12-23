using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Windows;
using System.Drawing;
using System.Configuration;

public partial class RconEod : System.Web.UI.Page
{
    BASS.BrinksArya.BusinessLogicLayer.Branch objbr = new Branch();
    BASS.BrinksArya.BusinessLogicLayer.Common objCommon = new Common();
    BASS.BrinksArya.BusinessLogicLayer.BurialAccount objBurial = new BurialAccount();
    BASS.BrinksArya.BusinessLogicLayer.Burial Obj = new Burial();
    DataView dv;
    DataTable dt;
    string Min_date,Max_Date;

    
    protected void Page_Load(object sender, EventArgs e)
    {
     
        if (!IsPostBack)
        {
            ViewState["Griddata"] = "";
            lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" + 
                              "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" + 
                              "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" +
                              "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" +
                              "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings["version"] + "</font>&nbsp;" +
                              "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings["servername1"] + " Server</font>";
                lblusername.Text = " " + Convert.ToString( Session["UserName"]);
                imglogo.ImageUrl = "~/Images/logo.gif";
                lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd.";
                athelp.HRef = "#";
                athelp.HRef = "#";
                atso.HRef = "~/Logout.aspx";

            txttransactiondate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            ViewState["SortOn"] = "Desc";
            ViewState["SortBy"] = "transdate";
            objbr.WhereClause = Session["BRANCH_IDS"] + "";
            objbr.OrderBy = " Order by branchname";
            //ddlbranch.DataSource = objbr.Getbranch(true);
            //ddlbranch.DataBind();
            objbr.Dispose();
            GridBind();
            
        }
    }
    protected void btnEOD_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["Griddata"] = "";
            ViewState["SortOn"] = "Desc";
            ViewState["SortBy"] = "transdate";
            GridBind();
        }
        catch (Exception ex)
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured Please contact Admin!!')", true);
        }


    }

    private void GridBind()
    {
        //if (ddlbranch.SelectedIndex > 0)
        //{
        //    objBurial.branchid = ddlbranch.SelectedItem.Value;
        //}
        //else
        //{
        //    objBurial.branchid = Session["branchids"] + "";
        //}
        if (txttransactiondate.Text != "")
        {
            objBurial.TransactionDate = objCommon.GetUSFormatDate(txttransactiondate.Text);
        }
        else
        {
            objBurial.TransactionDate = "";
        }


        objBurial.Flag = ddlFlag.SelectedValue;


        // objBurial.IsApproved = 0;
        //objBurial.SortBy = ViewState["SortBy"] + "";
       // objBurial.SortOn = ViewState["SortOn"] + "";
        //  objBurial.BillToCustomer = 14;
      // System.Data.DataSet ds = objBurial.GetBurialDayEndData_Branch();

        dv = new DataView();
        if (ViewState["Griddata"].ToString() != "")
        {
            dt = (DataTable)ViewState["Griddata"];
            dv = new DataView(dt);
        }
        else
        {

            dv = objBurial.GetBurialDayEndData_Recon().Tables[0].DefaultView;
            dv.Sort = ViewState["SortBy"] + "  " + ViewState["SortOn"];
        }
      
       // dv = objBurial.GetBurialDayEndData_Branch().Tables[0].DefaultView;
        //dv.Sort = ViewState["SortBy"] + "  " + ViewState["SortOn"];
        

        if (dv.Table.Rows.Count == 0)
        {
            
            dv.Table.Rows.Add(dv.Table.NewRow());
            //ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
            GridBurialDayEnd.DataSource = dv;
            
            GridBurialDayEnd.DataBind();
            ViewState["Griddata"] = "";
            int columncount = GridBurialDayEnd.Rows[0].Cells.Count;
            GridBurialDayEnd.Rows[0].Cells.Clear();
            GridBurialDayEnd.Rows[0].Cells.Add(new TableCell());
            GridBurialDayEnd.Rows[0].Cells[0].ColumnSpan = columncount;
            GridBurialDayEnd.Rows[0].Cells[0].Text = "No Records Found";

        }
        else
        {
            dt = new DataTable();
            dt = dv.ToTable();
            ViewState["Griddata"] = dt;
           DataRow[] foundrow;
           if (ddlFlag.SelectedValue == "Pending")
           {
               foundrow = dt.Select("isAllowToDayEnd = 1", "transdate asc", DataViewRowState.CurrentRows);
               if (foundrow.Length > 0)
               {
                   Min_date = Convert.ToDateTime(foundrow[0]["transdate"]).ToString("dd/MM/yyyy");
               }
           }
           else if(ddlFlag.SelectedValue == "Completed")
           {
               foundrow = dt.Select("isAllowToDayEnd = 1", "transdate desc", DataViewRowState.CurrentRows);
               if (foundrow.Length > 0)
               {
                   Max_Date = Convert.ToDateTime(foundrow[0]["transdate"]).ToString("dd/MM/yyyy");
               }
           }
         
         
            GridBurialDayEnd.DataSource = ViewState["Griddata"];
            GridBurialDayEnd.DataBind();
        }
    }
    protected void GridBurialDayEnd_RowCreated(object sender, GridViewRowEventArgs e)
    {
     
        GridViewRow gvRow_1 = e.Row;
        if (gvRow_1.RowType == DataControlRowType.Header)
        {
            GridViewRow gvrow_2 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
            //TableCell cell0 = new TableCell();
            //cell0.Text = "";
            //cell0.HorizontalAlign = HorizontalAlign.Center;
            //cell0.ColumnSpan = 1;
            //cell0.BorderColor = Color.Black;


            TableCell cell1 = new TableCell();

            cell1.Text = "";
            cell1.HorizontalAlign = HorizontalAlign.Center;
            cell1.ColumnSpan = 2;
            cell1.BorderWidth = 1;
            cell1.BorderColor = Color.Black;

            TableCell cell6 = new TableCell();
            cell6.Text = "Route Summary";
            cell6.Font.Size = 9;
            cell6.ForeColor = Color.Black;
            cell6.BackColor = Color.LightSteelBlue ;
            cell6.HorizontalAlign = HorizontalAlign.Center;
            cell6.ColumnSpan = 6;
            cell6.BorderWidth = 1;
            cell6.BorderColor = Color.Black;

            TableCell cell2 = new TableCell();
            cell2.Text = "Pickup-Set to Contain VS Physical Cash";
            cell2.Font.Size = 9;
            cell2.BackColor = Color.Yellow;
            cell2.ForeColor = Color.Black;
            cell2.HorizontalAlign = HorizontalAlign.Center;
            cell2.ColumnSpan = 4;
            cell2.BorderWidth = 1;
            cell2.BorderColor = Color.Black;
            TableCell cell3 = new TableCell();
            cell3.Text = "Bank Deposit-Set to contain VS Actual Deposit";
            cell3.Font.Size = 9;
            cell3.BackColor = Color.Wheat;
            cell3.ForeColor = Color.Black;
            cell3.HorizontalAlign = HorizontalAlign.Center;
            cell3.ColumnSpan = 4;
            cell3.BorderWidth = 1;
            cell3.BorderColor = Color.Black;
            TableCell cell4 = new TableCell();
            cell4.Text = "Discrepancy";
            cell4.Font.Size = 9;
            cell4.ForeColor = Color.White;
            cell4.BackColor = Color.Orange;
            cell4.HorizontalAlign = HorizontalAlign.Center;
            cell4.ColumnSpan = 2;
            cell4.BorderWidth = 1;
            cell4.BorderColor = Color.Black;
            TableCell cell5 = new TableCell();
            cell5.Text = "Bank Statement Recon";
            cell5.Font.Size = 9;
            cell5.ForeColor = Color.White;
            cell5.BackColor = Color.SteelBlue;
            cell5.HorizontalAlign = HorizontalAlign.Center;
            cell5.ColumnSpan = 3;
            cell5.BorderWidth = 1;
            cell5.BorderColor = Color.Black;
          //  gvrow_2.Cells.Add(cell0);
            gvrow_2.Cells.Add(cell1);
            gvrow_2.Cells.Add(cell6);
            gvrow_2.Cells.Add(cell2);
            gvrow_2.Cells.Add(cell3);
            gvrow_2.Cells.Add(cell4);
            gvrow_2.Cells.Add(cell5);
            GridBurialDayEnd.Controls[0].Controls.AddAt(0, gvrow_2);
        }
    }
    protected void GridBurialDayEnd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#ffff00'");


            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;");

          
            ImageButton imgRght = e.Row.FindControl("cmdRight") as ImageButton;
            ImageButton imgRollback = e.Row.FindControl("cmdRollback") as ImageButton;
            Label lblIsAllowed = e.Row.FindControl("lblIsAllowToDayEnd") as Label;
            Label TransDate = e.Row.FindControl("lbltransdate") as Label;
          //  Label Remarks = e.Row.FindControl("lblremarks") as Label;
            Label depopickupamt = e.Row.FindControl("lbldepopickupamount") as Label;
            Label depositamt = e.Row.FindControl("lbldepositamount") as Label;
            Label lblActualdepoamount = e.Row.FindControl("lblActualdepositamount") as Label;
            Label Phydiscramt = e.Row.FindControl("lblPhydiscrepancyamount") as Label;
            Label Depositdiscramt = e.Row.FindControl("lblDepositdiscrepancyamount") as Label;
           // Label consildateddiscrep = e.Row.FindControl("lblconsolidateddiscripancy") as Label;
            Label lblTotdiscramt = e.Row.FindControl("lblTotdiscrepancyamount") as Label;
            Label lblPhydiscrepancyamountPending = e.Row.FindControl("lblPhydiscrepancyamountPending") as Label;
            Label lblDepositdiscrepancyamountPending = e.Row.FindControl("lblDepositdiscrepancyamountPending") as Label;

        
         //   Label lblremark = e.Row.FindControl("lblremarks") as Label;
            Label Discr = e.Row.FindControl("lbldiff") as Label;
            Label pending = e.Row.FindControl("lblPendingDiscrEntry") as Label;
            if (TransDate.Text != "")
            {
                TransDate.Text = Convert.ToDateTime(TransDate.Text).ToString("dd/MM/yyyy");  
            }
           
            if (lblIsAllowed.Text == "1")
            {
                if (ddlFlag.SelectedValue == "Pending" && Min_date == TransDate.Text )
                {
                    imgRght.Visible = true;
                    imgRollback.Visible = false;
                }
                if (ddlFlag.SelectedValue == "Completed" && Max_Date == TransDate.Text )
                {
                    imgRght.Visible = false;
                    imgRollback.Visible = true;
                }
          

            }
            else
            {
               // Remarks.ForeColor = System.Drawing.Color.Red;
                imgRght.Visible = false;
                // imgrong.Visible = true;
            }
            if (pending.Text != "")
            {
                if (Convert.ToDouble(pending.Text) > 0 || Convert.ToDouble(pending.Text) < 0)
                {
                    pending.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    pending.ForeColor = System.Drawing.Color.Black;
                }
            }
            if (depopickupamt.Text != "" && depositamt.Text != "" && Phydiscramt.Text != "" && Depositdiscramt.Text != "")
            {

                if ((Convert.ToDouble(depopickupamt.Text) == Convert.ToDouble(Convert.ToDouble(lblActualdepoamount.Text) + Convert.ToDouble(Phydiscramt.Text) + Convert.ToDouble(Depositdiscramt.Text) )) )
                {
                    depositamt.ForeColor = System.Drawing.Color.Black;
                    Phydiscramt.ForeColor = System.Drawing.Color.Black;
                    Depositdiscramt.ForeColor = System.Drawing.Color.Black;
                   // consildateddiscrep.ForeColor = System.Drawing.Color.Black;
                    lblTotdiscramt.ForeColor = System.Drawing.Color.Black;
                    Discr.ForeColor = System.Drawing.Color.Black;
                    lblPhydiscrepancyamountPending.ForeColor = System.Drawing.Color.Black;
                    lblDepositdiscrepancyamountPending.ForeColor = System.Drawing.Color.Black;
                }
                else
                {
                    depositamt.ForeColor = System.Drawing.Color.Red;
                    Phydiscramt.ForeColor = System.Drawing.Color.Red;
                    Depositdiscramt.ForeColor = System.Drawing.Color.Red;
                   // consildateddiscrep.ForeColor = System.Drawing.Color.Red;
                    lblTotdiscramt.ForeColor = System.Drawing.Color.Red;
                    Discr.ForeColor = System.Drawing.Color.Red;
                    lblPhydiscrepancyamountPending.ForeColor = System.Drawing.Color.Red;
                    lblDepositdiscrepancyamountPending.ForeColor = System.Drawing.Color.Red;
                }
                

            }

            //GridView gv = e.Row.FindControl("gvChildGrid") as GridView;
            //if (TransDate.Text != "" && Convert.ToString(TransDate.Text) != null)
            //{
            //    Common objj = new Common();
            //    Obj.TransactionDate = objj.GetUSFormatDate(TransDate.Text);
            //}

            //Obj.Flag = "";// ddlFlag.SelectedValue;
            // DataSet ds = Obj.GetBurialDayendprocessChild_1();
            // gv.DataSource = ds;
            //gv.DataBind();
        }
    }
    protected void gvChildGrid_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        // BrinksArya.BusinessLogicLayer.Burial Obj = new BrinksArya.BusinessLogicLayer.Burial();
        if (e.CommandName == "billtocustomer")
        {
            hdnBilltocustomername.Value = e.CommandArgument.ToString();
            // GetBilltocustomerid();
            GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
            Label lblTransdate = row.FindControl("lbltransdate") as Label;
            hdnTransdate.Value = lblTransdate.Text;
            //BindBurialBranchwise();
            //BindBurialcashdeposit();
        }

    }


    protected void GridBurialDayEnd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridBurialDayEnd.PageIndex = e.NewPageIndex;
            GridBind();
        }
        catch (Exception)
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
        }
    }
    private string getSortDirectionString(SortDirection sortDirection)
    {
        string newSortDirection = String.Empty;
        if (sortDirection == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
        }
        else
        {
            newSortDirection = "DESC";
        }
        return newSortDirection;
    }
    protected void GridBurialDayEnd_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

            if (Page.IsValid == true )
            {

                try
                {

                    string strSort = e.SortExpression;
                    ViewState["SortBy"] = strSort;

                    GridBind_1();
                }
                catch (Exception)
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
                }
            }


    }

    private void GridBind_1()
    {

       // objBurial.SortOn = ViewState["SortOn"] + "";
        //if (ddlbranch.SelectedIndex > 0)
        //{
        //    objBurial.branchid = ddlbranch.SelectedItem.Value;
        //}
        //else
        //{
        //    objBurial.branchid = Session["branchids"] + "";
        //}
        if (txttransactiondate.Text != "")
        {
            objBurial.TransactionDate = objCommon.GetUSFormatDate(txttransactiondate.Text);
        }
        else
        {
            objBurial.TransactionDate = "";
        }
        // objBurial.TransactionDate = Convert.ToDateTime(txttransactiondate.Text);
        objBurial.Flag = ddlFlag.SelectedValue;
        //objBurial.SortBy = "";
      //  System.Data.DataSet ds = objBurial.GetBurialDayEndData_Branch();
        if (ViewState["Griddata"].ToString() != "")
        {
            dt = (DataTable)ViewState["Griddata"];
            dv = new DataView(dt);
        }
        else
        {
            dv = objBurial.GetBurialDayEndData_Recon().Tables[0].DefaultView;
        }
      

      
       
        if (ViewState["SortOn"].ToString() == "Asc")
        {
            ViewState["SortOn"] = "Desc";

            dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Descending);
        }
        else
        {
            ViewState["SortOn"] = "Asc";
            dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Ascending);
        }
      if (dv.Table.Rows.Count == 0)
        {
            dv.Table.Rows.Add(dv.Table.NewRow());
            //ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
            GridBurialDayEnd.DataSource = dv;
            GridBurialDayEnd.DataBind();
            ViewState["Griddata"] = "";
            int columncount = GridBurialDayEnd.Rows[0].Cells.Count;
            GridBurialDayEnd.Rows[0].Cells.Clear();
            GridBurialDayEnd.Rows[0].Cells.Add(new TableCell());
            GridBurialDayEnd.Rows[0].Cells[0].ColumnSpan = columncount;
            GridBurialDayEnd.Rows[0].Cells[0].Text = "No Records Found";

        }
        else
        {
            dt = new DataTable();
            dt = dv.ToTable();
            ViewState["Griddata"] = dt;
            DataRow[] foundrow;
            if (ddlFlag.SelectedValue == "Pending")
            {
                foundrow = dt.Select("isAllowToDayEnd = 1", "transdate asc", DataViewRowState.CurrentRows);
                if (foundrow.Length > 0)
                {
                    Min_date = Convert.ToDateTime(foundrow[0]["transdate"]).ToString("dd/MM/yyyy");
                }
            }
            else if (ddlFlag.SelectedValue == "Completed")
            {
                foundrow = dt.Select("isAllowToDayEnd = 1", "transdate desc", DataViewRowState.CurrentRows);
                if (foundrow.Length > 0)
                {
                    Max_Date = Convert.ToDateTime(foundrow[0]["transdate"]).ToString("dd/MM/yyyy");
                }
            }
            GridBurialDayEnd.DataSource = ViewState["Griddata"];
            GridBurialDayEnd.DataBind();
        }

    }

    protected override void OnPreRender(System.EventArgs e)
    {
        base.OnPreRender(e);
        if (hdnVisibleDiv.Value == "1")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "show", "divexpandcollapse('" + hdnDivcallid.Value + "');", true);
        }

    }
  
    protected void GridBurialDayEnd_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        
        try
        {
            Common objj = new Common();

            if (e.CommandName == "Plus")
            {

                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                GridView gv = row.FindControl("gvChildGrid") as GridView;
                Label TransDate = row.FindControl("lbltransdate") as Label;
                Obj.TransactionDate = TransDate.Text;
                Obj.Flag = "";// ddlFlag.SelectedValue;
                DataSet ds = Obj.GetBurialDayendprocessChild_1();
                gv.DataSource = ds;
                gv.DataBind();

            }
            if (e.CommandName == "Rollback")
            {
              
                    GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

                   
                      ImageButton imgRollback = row.FindControl("cmdRollback") as ImageButton;
                  
                  
                          
                     

                   // Label br_id = row.FindControl("lblbranchid") as Label;
                    Label trndate = row.FindControl("lbltransdate") as Label;
                   // objBurial.branchid = br_id.Text;
                    objBurial.TransDate = Convert.ToDateTime(objj.GetUSFormatDate(trndate.Text));
                    int ret = objBurial.RollbackBurialDayEndData_Recon();

                    if (ret > 0)
                    {
                        ViewState["Griddata"] = "";

                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('EOD Process Rolled back Successfully')", true);
                        GridBurialDayEnd.EditIndex = -1;
                        GridBind_1();
                    }
                
                
            }
            if (e.CommandName == "Right")
            {
                //  int index = Convert.ToInt32(e.CommandArgument.ToString());

                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                //Label br_id = row.FindControl("lblbranchid") as Label;
                Label trndate = row.FindControl("lbltransdate") as Label;
                Label lblIsAllowed = row.FindControl("lblIsAllowToDayEnd") as Label;


                Label lblAllPK = row.FindControl("lbl_AllPK") as Label;
                Label lblAttpk = row.FindControl("lbl_AttPK") as Label;
                Label lblPNPK = row.FindControl("lbl_PNPK") as Label;
                Label lblAllDEP = row.FindControl("lbl_AllDEP") as Label;
                Label lblattdep = row.FindControl("lbl_AttDEP") as Label;
                Label lblpendep = row.FindControl("lbl_PN_DEP") as Label;
                //pickup
                Label lblpickdepslip = row.FindControl("lbldepopickupamount") as Label;
                Label lblpickactual = row.FindControl("lblphypickupamount") as Label;
                Label lblpickdescr = row.FindControl("lbldiff") as Label;
                Label lblpickpendingddesc = row.FindControl("lblPhydiscrepancyamountPending") as Label;

                //Deposit
                Label lbldepdepslip = row.FindControl("lbldepositamount") as Label;
                Label lbldepactual = row.FindControl("lblActualdepositamount") as Label;
                Label lbldepdesc = row.FindControl("lblDepositdiscrdiffamount") as Label;
                Label lbldeppendingdesc = row.FindControl("lblDepositdiscrepancyamountPending") as Label;
                //descrepency

                Label lbltotdesc = row.FindControl("lblTotdiscrepancyamount") as Label;
                Label lblpenddesc = row.FindControl("lblPendingDiscrEntry") as Label;

                //asperbranch & bank

                Label lbldepasperbranch = row.FindControl("lblDep_as_Per_Branch") as Label;
                Label lbldepasperbank = row.FindControl("lblDep_as_Per_BnkStatement") as Label;
                Label lbldiff = row.FindControl("lblDifference") as Label;

                //old

               // Label pickupamount_slip = row.FindControl("lbldepopickupamount") as Label;
               // Label pickupamount_phy = row.FindControl("lblphypickupamount") as Label;
               // Label depositamt = row.FindControl("lbldepositamount") as Label;
                Label pickup_discrp = row.FindControl("lblPhydiscrepancyamount") as Label;
                Label depo_discrp = row.FindControl("lblDepositdiscrepancyamount") as Label;
                //Label total_discrp = row.FindControl("lblTotdiscrepancyamount") as Label;
                //Label remarks = row.FindControl("lblremarks") as Label;
                //Label consolidateDiscr = row.FindControl("lblconsolidateddiscripancy") as Label;
                //Label actual_depo_amt = row.FindControl("lblActualdepositamount") as Label;

                //if (lblIsAllowed.Text == "1" && Convert.ToDateTime(trndate.Text) < Convert.ToDateTime(txttransactiondate.Text) )
                //{
                    

                //}

                //objBurial.branchid = br_id.Text;
                //objBurial.TransDate = Convert.ToDateTime(objj.GetUSFormatDate(trndate.Text));
                //objBurial.PickupAmount_Slip = Convert.ToDouble(pickupamount_slip.Text);
                //objBurial.PickupAmount_Phy = Convert.ToDouble(pickupamount_phy.Text);
                //objBurial.DepositAmount = Convert.ToDouble(depositamt.Text);
                //objBurial.Pickup_Discripancy = Convert.ToDouble(pickup_discrp.Text);
                //objBurial.Deposit_Discripancy =  Convert.ToDouble(depo_discrp.Text);
                //objBurial.Total_Discripancy = Convert.ToDouble(total_discrp.Text);
                //Convert.ToInt32("1010"); //
                //objBurial.IsApproved = Convert.ToInt32("1");
                //objBurial.Consolidateddiscrepancy = 0; // Convert.ToDouble(consolidateDiscr.Text);
                //objBurial.Actual_deposit_amt = Convert.ToDouble(actual_depo_amt.Text);


                //objBurial.branchid = br_id.Text;
                objBurial.TransDate = Convert.ToDateTime(objj.GetUSFormatDate(trndate.Text));


                objBurial.AllPK = Convert.ToInt32(lblAllPK.Text);
                objBurial.ATTPK = Convert.ToInt32(lblAttpk.Text);
                objBurial.PENPK = Convert.ToInt32(lblPNPK.Text);
                objBurial.ALLDEP = Convert.ToInt32(lblAllDEP.Text);
                objBurial.ATTDEP = Convert.ToInt32(lblattdep.Text);
                objBurial.PENDEP= Convert.ToInt32(lblpendep.Text);

                objBurial.Pickupdepositslip = Convert.ToDouble(lblpickdepslip.Text);
                objBurial.Pickupactual = Convert.ToDouble(lblpickactual.Text);
                objBurial.Pickupdescr = Convert.ToDouble(lblpickdescr.Text);
                objBurial.Pickuppendingdescr = Convert.ToDouble(lblpickpendingddesc.Text);


                objBurial.Depdepositslip = Convert.ToDouble(lbldepdepslip.Text);
                objBurial.Depactual = Convert.ToDouble(lbldepactual.Text);
                objBurial.Deppdescr = Convert.ToDouble(lbldepdesc.Text);
                objBurial.Deppendingdescr = Convert.ToDouble(lbldeppendingdesc.Text);

                objBurial.Totaldescr = Convert.ToDouble(lbltotdesc.Text);
                objBurial.PendingDesc = Convert.ToDouble(lblpenddesc.Text);

                objBurial.Depperbranch = Convert.ToDouble(lbldepasperbranch.Text);
                objBurial.Depperbank = Convert.ToDouble(lbldepasperbank.Text);
                objBurial.Diff = Convert.ToDouble(lbldiff.Text);

                objBurial.AddedBy = Convert.ToInt32(Session["userid"] + "");






                int ret = objBurial.InsertBurialDayEnd_Recon();
                if (ret == 0)
                {
                    ViewState["Griddata"] = "";
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Day end Process Completed Successfully')", true);
                    GridBurialDayEnd.EditIndex = -1;
                    GridBind_1();
                }
                else if (Convert.ToString(ret) == "-1" || Convert.ToString(ret) == "-3")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Contact Administrator')", true);
                }
                else if (Convert.ToString(ret) == "-2")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Day end Process already completed')", true);
                }
            }
        }
        catch (Exception)
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured Contact Admin!!')", true);
        }
    }
}