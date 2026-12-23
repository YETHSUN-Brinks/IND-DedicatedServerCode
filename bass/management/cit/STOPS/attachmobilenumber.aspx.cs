using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Collections;

public partial class management_cit_STOPS_attachmobilenumber : System.Web.UI.Page
{
    public string stopid, billtocustomerid, billtocustomer, branchid, customerid;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            ViewState["AllocatedPn"] = "";
            ViewState["AllocatedEmail"] = "";
            ViewState["Final"] = "";
            ViewState["EmailFinal"] = "";
            if (Request.QueryString["branchid"] != "" && Request.QueryString["stopid"] != "" && Request.QueryString["billtocustomerid"] != "" && Request.QueryString["billtocustomer"] != "" && Request.QueryString["customerid"].ToString() != "")
            {
                stopid = Request.QueryString["stopid"].ToString();
                billtocustomerid = Request.QueryString["billtocustomerid"].ToString();
                billtocustomer = Request.QueryString["billtocustomer"].ToString();
                branchid = Request.QueryString["branchid"].ToString();
                customerid = Request.QueryString["customerid"].ToString();
            }
            CreateAllocatedPnGridStructure();
            CreateAllocatedEmailGridStructure();
            CreatePnNoGridStructure();
            CreateEmailGridStructure();
            BindBranch();
            BindBillingCust();


            ddlbranch.SelectedValue = branchid;
            ddlbillingcust.SelectedValue = billtocustomerid;
            ddlstopid.SelectedValue = stopid;
            if (!string.IsNullOrEmpty(branchid) && !string.IsNullOrEmpty(billtocustomerid))
            {
                BindCustomer(Convert.ToInt32(branchid), Convert.ToInt32(billtocustomerid));
                ddlcitcustomer.SelectedValue = customerid;
            }
            else
            {
                BindCustomer(-1, -1);
            }

            BindCITLoc();
            Stops objcit = new Stops();
            DataTable dt = objcit.GetCustomer_Mobile_Details(stopid, billtocustomerid);
            DataTable dt1 = objcit.GetCustomer_Email_Details(stopid, billtocustomerid);
            if (dt.Rows.Count > 0)
            {
                ViewState["Final"] = dt;
                gridFinal.DataSource = dt;
                gridFinal.DataBind();
            }
            if (dt1.Rows.Count > 0)
            {
                ViewState["EmailFinal"] = dt1;
                gridEmailFinal.DataSource = dt1;
                gridEmailFinal.DataBind();
            }
            objcit.Dispose();
        }
        else
        {
            branchid = ddlbranch.SelectedValue;
            billtocustomerid = ddlbillingcust.SelectedValue;
            stopid = ddlstopid.SelectedValue;
            billtocustomer = ddlbillingcust.SelectedItem.Text;
            if (ViewState["EmailFinal"].ToString() == "")
            {
                CreateEmailGridStructure();
            }
            if (ViewState["Final"].ToString() == "")
            {
                CreatePnNoGridStructure();
            }

            foreach (ListItem item in ddlstopid.Items)
            {
                if (item.Text.Contains("ASSIGNED"))
                {
                    item.Attributes.Add("style", "color:green");
                }
                else
                {
                    item.Attributes.Add("style", "color:blue");
                }
            }
        }

    }

    private void BindCustomer(int branchid, int billtocustomerid)
    {
        BranchCustomer objcust = new BranchCustomer();
        objcust.OrderBy = " Order by customername";
        objcust.WhereClause = " where branchid=" + branchid + "  and  billtocustomerid = " + billtocustomerid;

        ddlcitcustomer.DataSource = objcust.GetBranchCustomer(true);
        ddlcitcustomer.DataBind();
        objcust.Dispose();
    }

    private void BindBillingCust()
    {
        BiilToCust objbillingcust = new BiilToCust();
        objbillingcust.OrderBy = " Order by billtocustomer";
        if (ddlbranch.SelectedValue != "")
        {
            //     objbillingcust.WhereClause = " where branchid=" + ddlbranch.SelectedValue;
        }

        ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(true);
        ddlbillingcust.DataBind();
        objbillingcust.Dispose();
    }

    private void BindBranch()
    {
        Branch obj = new Branch();
        obj.WhereClause = Session["BRANCH_IDS"] + "";
        ddlbranch.DataSource = obj.Getbranch(true);
        ddlbranch.DataBind();
        obj.Dispose();
    }

    private void CreateAllocatedEmailGridStructure()
    {
        Stops objcit = new Stops();
        DataTable AllocatedDS;
        if (ViewState["AllocatedEmail"] == "")
        {

            AllocatedDS = objcit.GetEmailDetails_BillingCustomerwise(billtocustomerid, stopid);

        }
        else
        {
            AllocatedDS = (DataTable)ViewState["AllocatedEmail"];
        }
        if (AllocatedDS.Rows.Count > 0)
        {
            ViewState["AllocatedEmail"] = AllocatedDS;
            gridEmailallocated.DataSource = AllocatedDS;
            gridEmailallocated.DataBind();
        }
        else
        {
            DataTable CDT = CreateEmailDataTable();
            gridEmailallocated.DataSource = CDT;
            gridEmailallocated.DataBind();

            int columncount = gridEmailallocated.Rows[0].Cells.Count;
            gridEmailallocated.Rows[0].Cells.Clear();
            gridEmailallocated.Rows[0].Cells.Add(new TableCell());
            gridEmailallocated.Rows[0].Cells[0].ColumnSpan = columncount;
            gridEmailallocated.Rows[0].Cells[0].Text = "No Records Found";

        }
    }

    private void CreateAllocatedPnGridStructure()
    {
        Stops objcit = new Stops();
        DataTable AllocatedDS;
        if (ViewState["AllocatedPn"] == "")
        {
            AllocatedDS = objcit.GetMobileDetails_BillingCustomerwise(billtocustomerid, stopid);
        }
        else
        {
            AllocatedDS = (DataTable)ViewState["AllocatedPn"];
        }
        if (AllocatedDS.Rows.Count > 0)
        {
            ViewState["AllocatedPn"] = AllocatedDS;
            gridallocated.DataSource = AllocatedDS;
            gridallocated.DataBind();
        }
        else
        {
            DataTable CDT = CreatePnNoDataTable();
            gridallocated.DataSource = CDT;
            gridallocated.DataBind();

            int columncount = gridallocated.Rows[0].Cells.Count;
            gridallocated.Rows[0].Cells.Clear();
            gridallocated.Rows[0].Cells.Add(new TableCell());
            gridallocated.Rows[0].Cells[0].ColumnSpan = columncount;
            gridallocated.Rows[0].Cells[0].Text = "No Records Found";

        }

    }

    private void CreateEmailGridStructure()
    {
        DataTable CDT = CreateEmailDataTable();
        gridEmailFinal.DataSource = CDT;
        gridEmailFinal.DataBind();
        if (ViewState["EmailFinal"].ToString() == "")
        {
            int columncount = gridEmailFinal.Rows[0].Cells.Count;
            gridEmailFinal.Rows[0].Cells.Clear();
            gridEmailFinal.Rows[0].Cells.Add(new TableCell());
            gridEmailFinal.Rows[0].Cells[0].ColumnSpan = columncount;
            gridEmailFinal.Rows[0].Cells[0].Text = "No Records Found";
        }
    }

    private void CreatePnNoGridStructure()
    {
        DataTable CDT = CreatePnNoDataTable();
        gridFinal.DataSource = CDT;
        gridFinal.DataBind();
        if (ViewState["Final"].ToString() == "")
        {
            int columncount = gridFinal.Rows[0].Cells.Count;
            gridFinal.Rows[0].Cells.Clear();
            gridFinal.Rows[0].Cells.Add(new TableCell());
            gridFinal.Rows[0].Cells[0].ColumnSpan = columncount;
            gridFinal.Rows[0].Cells[0].Text = "No Records Found";
        }
    }

    private DataTable CreatePnNoDataTable()
    {
        DataTable dTable = new DataTable();

        dTable.Columns.Add("customermobiledetailid");
        dTable.Columns.Add("billtocustomerid");
        dTable.Columns.Add("personname");
        dTable.Columns.Add("mobilenumber");
        dTable.Columns.Add("isRequiredOTPSMS");
        dTable.Columns.Add("isRequiredPickupSMS");
        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }

    private DataTable CreateEmailDataTable()
    {
        DataTable dTable = new DataTable();

        dTable.Columns.Add("customeremaildetailid");
        dTable.Columns.Add("billtocustomerid");
        dTable.Columns.Add("personname");
        dTable.Columns.Add("Emailid");
        dTable.Columns.Add("isRequiredOTPemail");
        dTable.Columns.Add("isRequiredPickupemail");
        dTable.Columns.Add("emailsendtype");
        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }

    protected void btnRight_Click(object sender, EventArgs e)
    {
        if (ViewState["AllocatedPn"].ToString() != "" || ViewState["Final"].ToString() != "")
        {

            DataTable allocatedpndt = (DataTable)ViewState["AllocatedPn"];
            DataTable Pn_finaltable;
            if (ViewState["Final"] != "")
            {
                Pn_finaltable = (DataTable)ViewState["Final"];
            }
            else
            {
                Pn_finaltable = allocatedpndt.Clone();
            }

            DataRow dr;
            int tmp = 0;
            foreach (GridViewRow item in gridallocated.Rows)
            {
                CheckBox chk = (item.FindControl("checkRow") as CheckBox);
                if (chk != null && chk.Checked == true)
                {
                    dr = Pn_finaltable.NewRow();
                    dr[0] = item.Cells[1].Text;
                    dr[1] = item.Cells[2].Text;
                    dr[2] = item.Cells[3].Text;
                    dr[3] = item.Cells[4].Text;
                    dr[4] = item.Cells[5].Text;
                    dr[5] = item.Cells[6].Text;

                    Pn_finaltable.Rows.InsertAt(dr, tmp);
                    allocatedpndt.Rows.RemoveAt(item.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (Pn_finaltable.Rows.Count == 0)
            {
                DataTable CDT = CreatePnNoDataTable();
                gridFinal.DataSource = CDT;
                gridFinal.DataBind();

                int columncount = gridFinal.Rows[0].Cells.Count;
                gridFinal.Rows[0].Cells.Clear();
                gridFinal.Rows[0].Cells.Add(new TableCell());
                gridFinal.Rows[0].Cells[0].ColumnSpan = columncount;
                gridFinal.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridFinal.DataSource = Pn_finaltable;
                gridFinal.DataBind();
            }
            if (allocatedpndt.Rows.Count == 0)
            {
                DataTable CDT = CreatePnNoDataTable();
                gridallocated.DataSource = CDT;
                gridallocated.DataBind();

                int columncount = gridallocated.Rows[0].Cells.Count;
                gridallocated.Rows[0].Cells.Clear();
                gridallocated.Rows[0].Cells.Add(new TableCell());
                gridallocated.Rows[0].Cells[0].ColumnSpan = columncount;
                gridallocated.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridallocated.DataSource = allocatedpndt;
                gridallocated.DataBind();
            }
            ViewState.Add("AllocatedPn", allocatedpndt);
            ViewState.Add("Final", Pn_finaltable);
        }
    }

    protected void btnremove_Click(object sender, EventArgs e)
    {
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please check')", true);

    }

    protected void btnADDpnno_Click(object sender, EventArgs e)
    {


        if (!String.IsNullOrEmpty(mobnumber.Text))
        {
            Stops objcit = new Stops();
            string res = objcit.CheckMobileNumberExistence(mobnumber.Text);

            if (res == "1")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Mobile number already exist')", true);
                mobnumber.Text = "";
                txtPnPersonname.Text = "";
                chk_IsSMSReq.Checked = false;
                chk_IsPickupSMSReq.Checked = false;
            }
            else
            {

                if (chk_IsSMSReq.Checked == true || chk_IsPickupSMSReq.Checked == true)
                {

                    if (txtPnPersonname.Text != "")
                    {


                        Boolean IsSMS = false, IsPSMS = false;
                        if (chk_IsSMSReq.Checked == true)
                        {
                            IsSMS = true;
                        }
                        else
                        {
                            IsSMS = false;
                        }
                        if (chk_IsPickupSMSReq.Checked == true)
                        {
                            IsPSMS = true;
                        }
                        else
                        {
                            IsPSMS = false;
                        }

                        DataTable dt = CreatePnNoDataTable();
                        if (ViewState["Final"].ToString() == "")
                        {
                            dt.Rows.RemoveAt(0);
                            DataRow addrow = dt.NewRow();
                            addrow[0] = 0;
                            addrow[1] = billtocustomerid + "";
                            addrow[2] = txtPnPersonname.Text;
                            addrow[3] = mobnumber.Text;
                            addrow[4] = IsSMS;
                            addrow[5] = IsPSMS;
                            dt.Rows.InsertAt(addrow, 0);
                            // dt.Rows.Add(0, billtocustomerid, txtPnPersonname.Text, mobnumber.Text, IsSMS, IsPSMS);
                            ViewState["Final"] = dt;
                        }
                        else
                        {

                            DataTable dt1 = (DataTable)ViewState["Final"];
                            DataRow[] drcheck = dt1.Select("mobilenumber='" + mobnumber.Text + "'");
                            if (drcheck.Count() > 0)
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Mobile number already exist')", true);
                                mobnumber.Text = "";
                                txtPnPersonname.Text = "";
                                chk_IsSMSReq.Checked = false;
                                chk_IsPickupSMSReq.Checked = false;
                            }
                            else
                            {
                                DataRow addrow = dt1.NewRow();
                                addrow[0] = 0;
                                addrow[1] = billtocustomerid + "";
                                addrow[2] = txtPnPersonname.Text;
                                addrow[3] = mobnumber.Text;
                                addrow[4] = IsSMS;
                                addrow[5] = IsPSMS;
                                dt1.Rows.InsertAt(addrow, 0);
                                //dt1.Rows.Add(0, billtocustomerid, txtPnPersonname.Text, mobnumber.Text, IsSMS, IsPSMS);
                                ViewState["Final"] = dt1;
                            }


                        }
                        mobnumber.Text = "";
                        txtPnPersonname.Text = "";
                        chk_IsSMSReq.Checked = false;
                        chk_IsPickupSMSReq.Checked = false;
                        gridFinal.DataSource = (DataTable)ViewState["Final"];
                        gridFinal.DataBind();
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter name.')", true);
                    }
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Check on Is OTP SMS Required or Is Pickup SMS required.')", true);
                }
            }
        }
        else
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Enter Mobile number')", true);
        }
    }

    protected void btnADDEmail_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtEmailid.Text))
        {
            Stops objcit = new Stops();
            string res = objcit.CheckEmailExistence(txtEmailid.Text);

            if (res == "1")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Email-Id already exist')", true);
                txtEmailid.Text = "";
                txtemailpersonnm.Text = "";
                chk_IsEmailReq.Checked = false;
                chk_IsPickupEmailReq.Checked = false;
            }
            else
            {
                if (chk_IsEmailReq.Checked == true || chk_IsPickupEmailReq.Checked == true)
                {
                    if (txtemailpersonnm.Text != "")
                    {
                        Boolean IsEmail = false, IsPEmail = false;
                        if (chk_IsEmailReq.Checked == true)
                        {
                            IsEmail = true;
                        }
                        else
                        {
                            IsEmail = false;
                        }
                        if (chk_IsPickupEmailReq.Checked == true)
                        {
                            IsPEmail = true;
                        }
                        else
                        {
                            IsPEmail = false;
                        }

                        DataTable dt = CreateEmailDataTable();
                        if (ViewState["EmailFinal"].ToString() == "")
                        {
                            dt.Rows.RemoveAt(0);
                            DataRow addrow = dt.NewRow();
                            addrow[0] = 0;
                            addrow[1] = billtocustomerid + "";
                            addrow[2] = txtemailpersonnm.Text;
                            addrow[3] = txtEmailid.Text;
                            addrow[4] = IsEmail;
                            addrow[5] = IsPEmail;
                            addrow[6] = ddlToemailCCemail.SelectedItem.Text;
                            dt.Rows.InsertAt(addrow, 0);
                            //  dt.Rows.Add(0, billtocustomerid + "", txtemailpersonnm.Text, txtEmailid.Text, IsEmail, IsPEmail);
                            ViewState["EmailFinal"] = dt;
                        }
                        else
                        {
                            DataTable dt1 = (DataTable)ViewState["EmailFinal"];
                            DataRow[] dremailcheck = dt1.Select("emailid='" + txtEmailid.Text + "'");
                            if (dremailcheck.Count() > 0)
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Email-Id already exist')", true);
                                txtEmailid.Text = "";
                                txtemailpersonnm.Text = "";
                                chk_IsEmailReq.Checked = false;
                                chk_IsPickupEmailReq.Checked = false;
                            }
                            else
                            {
                                DataRow addrow = dt1.NewRow();
                                addrow[0] = 0;
                                addrow[1] = billtocustomerid + "";
                                addrow[2] = txtemailpersonnm.Text;
                                addrow[3] = txtEmailid.Text;
                                addrow[4] = IsEmail;
                                addrow[5] = IsPEmail;
                                addrow[6] = ddlToemailCCemail.SelectedItem.Text;
                                dt1.Rows.InsertAt(addrow, 0);
                                // dt1.Rows.Add(0, billtocustomerid + "", txtemailpersonnm.Text, txtEmailid.Text, IsEmail, IsPEmail);
                                ViewState["EmailFinal"] = dt1;
                            }

                        }
                        txtEmailid.Text = "";
                        txtemailpersonnm.Text = "";
                        chk_IsEmailReq.Checked = false;
                        chk_IsPickupEmailReq.Checked = false;
                        gridEmailFinal.DataSource = (DataTable)ViewState["EmailFinal"];
                        gridEmailFinal.DataBind();
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter name.')", true);
                    }
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Check on Is OTP Email Required or Is Pickup Email required.')", true);
                }
            }
        }
        else
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Enter Email-Id')", true);
        }
    }

    protected void gridFinal_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Remove")
        {
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please check')", true);


            int i = Convert.ToInt32(e.CommandArgument.ToString());
            string mobnumber = gridFinal.Rows[i].Cells[4].Text;

            DataTable dt2 = (DataTable)ViewState["Final"];
            DataTable Allocatedpn_dt;
            if (ViewState["AllocatedPn"] != "")
            {
                Allocatedpn_dt = (DataTable)ViewState["AllocatedPn"];
            }
            else
            {
                Allocatedpn_dt = dt2.Clone();
            }
            DataRow[] dr = dt2.Select("mobilenumber ='" + mobnumber + "' and customermobiledetailid = 0 ");
            DataRow[] drmobiledetail = dt2.Select("mobilenumber ='" + mobnumber + "' and customermobiledetailid <> 0 ");
            if (dr.Count() > 0)
            {
                dt2.Rows.Remove(dr[0]);
                ViewState["Final"] = dt2;

                gridFinal.DataSource = (DataTable)ViewState["Final"];
                gridFinal.DataBind();
            }
            if (drmobiledetail.Count() > 0)
            {


                Allocatedpn_dt.Rows.Add(drmobiledetail[0].ItemArray);
                dt2.Rows.Remove(drmobiledetail[0]);
                ViewState["AllocatedPn"] = Allocatedpn_dt;
                ViewState["Final"] = dt2;

                gridFinal.DataSource = (DataTable)ViewState["Final"];
                gridFinal.DataBind();

                gridallocated.DataSource = (DataTable)ViewState["AllocatedPn"];
                gridallocated.DataBind();
            }




            if (gridallocated.Rows.Count == 0)
            {
                ViewState["AllocatedPn"] = "";
                CreateAllocatedPnGridStructure();
            }



            if (gridFinal.Rows.Count == 0)
            {
                ViewState["Final"] = "";
                CreatePnNoGridStructure();
            }

        }
    }

    protected void gridEmailFinal_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Remove")
        {
            // Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Removed Email')", true);

            int i = Convert.ToInt32(e.CommandArgument.ToString());
            string emailid = gridEmailFinal.Rows[i].Cells[4].Text;
            DataTable dt2 = (DataTable)ViewState["EmailFinal"];
            DataTable Allocatedemail_dt;
            if (ViewState["AllocatedEmail"] != "")
            {
                Allocatedemail_dt = (DataTable)ViewState["AllocatedEmail"];
            }
            else
            {
                Allocatedemail_dt = dt2.Clone();
            }

            DataRow[] dr = dt2.Select(" emailid ='" + emailid + "' and customeremaildetailid = 0 ");
            DataRow[] dremaildetail = dt2.Select("emailid ='" + emailid + "' and customeremaildetailid <> 0 ");
            if (dr.Count() > 0)
            {
                dt2.Rows.Remove(dr[0]);

                ViewState["EmailFinal"] = dt2;
                gridEmailFinal.DataSource = (DataTable)ViewState["EmailFinal"];
                gridEmailFinal.DataBind();
            }
            if (dremaildetail.Count() > 0)
            {


                Allocatedemail_dt.Rows.Add(dremaildetail[0].ItemArray);
                dt2.Rows.Remove(dremaildetail[0]);
                ViewState["AllocatedEmail"] = Allocatedemail_dt;
                ViewState["EmailFinal"] = dt2;

                gridEmailFinal.DataSource = (DataTable)ViewState["EmailFinal"];
                gridEmailFinal.DataBind();

                gridEmailallocated.DataSource = (DataTable)ViewState["AllocatedEmail"];
                gridEmailallocated.DataBind();
            }
            if (gridEmailallocated.Rows.Count == 0)
            {
                ViewState["AllocatedEmail"] = "";
                CreateAllocatedEmailGridStructure();
            }
            if (gridEmailFinal.Rows.Count == 0)
            {
                ViewState["EmailFinal"] = "";
                CreateEmailGridStructure();
            }
        }
    }

    protected void btnRight1_Click(object sender, EventArgs e)
    {
        if (ViewState["AllocatedEmail"].ToString() != "" || ViewState["EmailFinal"].ToString() != "")
        {

            DataTable allocatedEmaildt = (DataTable)ViewState["AllocatedEmail"];
            DataTable Email_finaltable;
            if (ViewState["EmailFinal"] != "")
            {
                Email_finaltable = (DataTable)ViewState["EmailFinal"];
            }
            else
            {
                Email_finaltable = allocatedEmaildt.Clone();
            }

            DataRow dr;
            int tmp = 0;
            foreach (GridViewRow item in gridEmailallocated.Rows)
            {
                CheckBox chk = (item.FindControl("checkRow") as CheckBox);
                if (chk != null && chk.Checked == true)
                {
                    dr = Email_finaltable.NewRow();
                    dr[0] = item.Cells[1].Text;
                    dr[1] = item.Cells[2].Text;
                    dr[2] = item.Cells[3].Text;
                    dr[3] = item.Cells[4].Text;
                    dr[4] = item.Cells[5].Text;
                    dr[5] = item.Cells[6].Text;
                    dr[6] = item.Cells[7].Text;
                    Email_finaltable.Rows.InsertAt(dr, tmp);
                    allocatedEmaildt.Rows.RemoveAt(item.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (Email_finaltable.Rows.Count == 0)
            {
                DataTable CDT = CreateEmailDataTable();
                gridEmailFinal.DataSource = CDT;
                gridEmailFinal.DataBind();

                int columncount = gridEmailFinal.Rows[0].Cells.Count;
                gridEmailFinal.Rows[0].Cells.Clear();
                gridEmailFinal.Rows[0].Cells.Add(new TableCell());
                gridEmailFinal.Rows[0].Cells[0].ColumnSpan = columncount;
                gridEmailFinal.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridEmailFinal.DataSource = Email_finaltable;
                gridEmailFinal.DataBind();
            }
            if (allocatedEmaildt.Rows.Count == 0)
            {
                DataTable CDT = CreateEmailDataTable();
                gridEmailallocated.DataSource = CDT;
                gridEmailallocated.DataBind();

                int columncount = gridEmailallocated.Rows[0].Cells.Count;
                gridEmailallocated.Rows[0].Cells.Clear();
                gridEmailallocated.Rows[0].Cells.Add(new TableCell());
                gridEmailallocated.Rows[0].Cells[0].ColumnSpan = columncount;
                gridEmailallocated.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridEmailallocated.DataSource = allocatedEmaildt;
                gridEmailallocated.DataBind();
            }
            ViewState.Add("AllocatedEmail", allocatedEmaildt);
            ViewState.Add("EmailFinal", Email_finaltable);
        }
    }

    protected void btnSave2_Click(object sender, EventArgs e)
    {
        Stops objCIT = new Stops();
        string res = "";
        if (ViewState["EmailFinal"] != "" && ViewState["Final"] != "")
        {
            res = objCIT.UPDATECUSTOMEER_MOBILE_EMAIL_DETAILS(stopid, Session["Userid"] + "", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);
            //   res = objCIT.Save_mobile_Email_Details(stopid, "1010", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);
        }
        else if (ViewState["EmailFinal"] != "" && ViewState["Final"] == "")
        {
            DataTable CDT = CreatePnNoDataTable();
            ViewState["Final"] = CDT;
            res = objCIT.UPDATECUSTOMEER_MOBILE_EMAIL_DETAILS(stopid, Session["Userid"] + "", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);
            //res = objCIT.Save_mobile_Email_Details(stopid, "1010", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);
        }
        else if (ViewState["EmailFinal"] == "" && ViewState["Final"] != "")
        {
            DataTable CDT = CreateEmailDataTable();
            ViewState["EmailFinal"] = CDT;
            res = objCIT.UPDATECUSTOMEER_MOBILE_EMAIL_DETAILS(stopid, Session["Userid"] + "", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);
            //res = objCIT.Save_mobile_Email_Details(stopid, "1010", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);
        }
        else
        {
            DataTable CDT1 = CreatePnNoDataTable();
            ViewState["Final"] = CDT1;
            DataTable CDT2 = CreateEmailDataTable();
            ViewState["EmailFinal"] = CDT2;
            res = objCIT.UPDATECUSTOMEER_MOBILE_EMAIL_DETAILS(stopid, Session["Userid"] + "", (DataTable)ViewState["EmailFinal"], (DataTable)ViewState["Final"]);

            //res = "-4";
        }
        if (res == "0")
        {
            ViewState["EmailFinal"] = "";
            ViewState["Final"] = "";
            CreatePnNoGridStructure();
            CreateEmailGridStructure();
            BindCITLoc();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Record save successfully')", true);
        }

        else if (res == "-1")
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error Occured')", true);
        }
        else
        {
            if (res == "-4")
            {
                ViewState["EmailFinal"] = "";
                ViewState["Final"] = "";
                CreatePnNoGridStructure();
                CreateEmailGridStructure();
                BindCITLoc();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No record found ')", true);
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Contact Admin ')", true);
            }

        }
    }

    protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlbranch.SelectedValue != "")
        {
            BindCITLoc();
        }
    }

    private void BindCITLoc()
    {
        Stops Objcit = new Stops();
        string br = "", billcustid = "", custid = "";

        if (ddlbranch.SelectedValue != "0")
        {
            br = ddlbranch.SelectedValue;
        }

        if (ddlbillingcust.SelectedValue != "0")
        {
            billcustid = ddlbillingcust.SelectedValue;
        }

        if (ddlcitcustomer.SelectedValue != "0")
        {
            custid = ddlcitcustomer.SelectedValue;
        }

        if (br == "" && billcustid == "" && custid == "")
        {

        }
        else
        {
            DataTable GetArrya = Objcit.GETCITSTOP(br, billcustid, custid);
            ddlstopid.DataSource = GetArrya;
            ddlstopid.DataBind();


            foreach (ListItem item in ddlstopid.Items)
            {
                if (item.Text.Contains("ASSIGNED"))
                {
                    item.Attributes.Add("style", "color:green");
                }
                else
                {
                    item.Attributes.Add("style", "color:blue");
                }
            }
        }

        ddlstopid.Items.Insert(0, new ListItem("--Select--", "0"));

        Objcit.Dispose();
    }

    protected void ddlbillingcust_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlbillingcust.SelectedValue != "")
        {
            BindCustomer(Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlbillingcust.SelectedValue));
            BindCITLoc();
        }
    }

    protected void ddlcitcustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlcitcustomer.SelectedValue != "")
        {
            BindCITLoc();
        }
    }

    protected void ddlstopid_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ddlstopid.SelectedValue != "0")
        {
            if (ddlbillingcust.SelectedValue != "0")
            {
                Stops objcit = new Stops();
                stopid = ddlstopid.SelectedValue;
                billtocustomer = ddlbillingcust.SelectedValue;
                DataTable dt = objcit.GetCustomer_Mobile_Details(ddlstopid.SelectedValue, ddlbillingcust.SelectedValue);
                DataTable dt1 = objcit.GetCustomer_Email_Details(ddlstopid.SelectedValue, ddlbillingcust.SelectedValue);
                DataTable AllocatedDS = objcit.GetMobileDetails_BillingCustomerwise(billtocustomerid, stopid);
                DataTable AllocatedemailDS = objcit.GetEmailDetails_BillingCustomerwise(billtocustomerid, stopid);

                // allocated email
                if (AllocatedemailDS.Rows.Count > 0)
                {
                    ViewState["AllocatedEmail"] = AllocatedemailDS;
                    gridEmailallocated.DataSource = AllocatedemailDS;
                    gridEmailallocated.DataBind();
                }
                else
                {
                    ViewState["AllocatedEmail"] = "";
                    DataTable CDT = CreateEmailDataTable();
                    gridEmailallocated.DataSource = CDT;
                    gridEmailallocated.DataBind();

                    int columncount = gridEmailallocated.Rows[0].Cells.Count;
                    gridEmailallocated.Rows[0].Cells.Clear();
                    gridEmailallocated.Rows[0].Cells.Add(new TableCell());
                    gridEmailallocated.Rows[0].Cells[0].ColumnSpan = columncount;
                    gridEmailallocated.Rows[0].Cells[0].Text = "No Records Found";

                }

                //allocated mobile
                if (AllocatedDS.Rows.Count > 0)
                {
                    ViewState["AllocatedPn"] = AllocatedDS;
                    gridallocated.DataSource = AllocatedDS;
                    gridallocated.DataBind();
                }
                else
                {
                    ViewState["AllocatedPn"] = "";
                    DataTable CDT = CreatePnNoDataTable();
                    gridallocated.DataSource = CDT;
                    gridallocated.DataBind();

                    int columncount = gridallocated.Rows[0].Cells.Count;
                    gridallocated.Rows[0].Cells.Clear();
                    gridallocated.Rows[0].Cells.Add(new TableCell());
                    gridallocated.Rows[0].Cells[0].ColumnSpan = columncount;
                    gridallocated.Rows[0].Cells[0].Text = "No Records Found";

                }

                // assigned mobile no to stop
                if (dt.Rows.Count > 0)
                {
                    ViewState["Final"] = dt;
                    gridFinal.DataSource = dt;
                    gridFinal.DataBind();
                }
                else
                {
                    ViewState["Final"] = "";
                    gridFinal.DataSource = dt;
                    gridFinal.DataBind();
                    CreatePnNoGridStructure();
                }
                // assigned emai-id to stop
                if (dt1.Rows.Count > 0)
                {
                    ViewState["EmailFinal"] = dt1;
                    gridEmailFinal.DataSource = dt1;
                    gridEmailFinal.DataBind();
                }
                else
                {
                    ViewState["EmailFinal"] = "";
                    gridEmailFinal.DataSource = dt1;
                    gridEmailFinal.DataBind();

                    CreateEmailGridStructure();
                }

                objcit.Dispose();
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Select Billing Customer ')", true);
            }
        }
        else
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Select Stop first ')", true);
        }
    }


    // Updated on 17-02-2017 ----------- Start-----------------------//      

    protected void btnRemoveEmail_Click(object sender, EventArgs e)
    {
        int result = 0;
        hfEmailnoid.Value = "";
        Stops objcit = new Stops();
        bool flag = false;

        foreach (GridViewRow item in gridEmailallocated.Rows)
        {
            CheckBox chk = (item.FindControl("checkRow") as CheckBox);
            if (chk != null && chk.Checked == true)
            {
                hfEmailnoid.Value += item.Cells[1].Text + ",";
            }
        }

        if (hfEmailnoid.Value != "")
        {

            hfEmailnoid.Value = hfEmailnoid.Value.Remove(hfEmailnoid.Value.Length - 1);

            result = objcit.DeleteemailIds(hfEmailnoid.Value);

            if (result > 0)
            {
                flag = true;
                DataTable dtremove = objcit.GetEmailDetails_BillingCustomerwise(billtocustomerid, stopid);

                if (dtremove.Rows.Count > 0)
                {
                    ViewState["AllocatedEmail"] = dtremove;
                    gridEmailallocated.DataSource = dtremove;
                    gridEmailallocated.DataBind();
                    hfEmailnoid.Value = "";
                }
                else
                {
                    ViewState["AllocatedEmail"] = "";
                    DataTable CDT = CreateEmailDataTable();
                    gridEmailallocated.DataSource = CDT;
                    gridEmailallocated.DataBind();

                    int columncount = gridEmailallocated.Rows[0].Cells.Count;
                    gridEmailallocated.Rows[0].Cells.Clear();
                    gridEmailallocated.Rows[0].Cells.Add(new TableCell());
                    gridEmailallocated.Rows[0].Cells[0].ColumnSpan = columncount;
                    gridEmailallocated.Rows[0].Cells[0].Text = "No Records Found";
                }

            }

            if (flag == true)
            {
                //Response.Write(@"<script language='javascript'>alert('Mobile no's deleted successfully.')</script>");

                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('email deleted successfully.')", true);
            }
        }
        else
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('select existing email first.')", true);
        }
    }


    protected void btnRemoveMobileno_Click(object sender, EventArgs e)
    {
        int result = 0;
        hfmobilenoid.Value = "";
        Stops objcit = new Stops();
        bool flag = false;

        foreach (GridViewRow item in gridallocated.Rows)
        {
            CheckBox chk = (item.FindControl("checkRow") as CheckBox);
            if (chk != null && chk.Checked == true)
            {
                hfmobilenoid.Value += item.Cells[1].Text + ",";
            }
        }

        if (hfmobilenoid.Value != "")
        {

            hfmobilenoid.Value = hfmobilenoid.Value.Remove(hfmobilenoid.Value.Length - 1);

            result = objcit.DeletemobileNo(hfmobilenoid.Value);

            if (result > 0)
            {
                flag = true;
                DataTable dt = objcit.GetMobileDetails_BillingCustomerwise(billtocustomerid, stopid);

                if (dt.Rows.Count > 0)
                {
                    ViewState["AllocatedPn"] = dt;
                    gridallocated.DataSource = dt;
                    gridallocated.DataBind();
                    hfmobilenoid.Value = "";
                }
                else
                {
                    ViewState["AllocatedPn"] = "";
                    DataTable CDT = CreatePnNoDataTable();
                    gridallocated.DataSource = CDT;
                    gridallocated.DataBind();

                    int columncount = gridallocated.Rows[0].Cells.Count;
                    gridallocated.Rows[0].Cells.Clear();
                    gridallocated.Rows[0].Cells.Add(new TableCell());
                    gridallocated.Rows[0].Cells[0].ColumnSpan = columncount;
                    gridallocated.Rows[0].Cells[0].Text = "No Records Found";
                }
            }

            if (flag == true)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Mobile no's deleted successfully.')", true);
            }
        }
        else
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('select existing mobile no first.')", true);
        }
    }


    // Updated on 17-02-2017 ----------- End-------------------------//
}