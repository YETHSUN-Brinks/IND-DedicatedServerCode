<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatm" CodeFile="editatm.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" MaintainScrollPositionOnPostback="true" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Src="~/Controls/PopMessageControl.ascx" TagName="PopMessageControl"
    TagPrefix="uc1" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <script src="../../../Js/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../../../Js/jquery-ui-1.8.17.custom.min.js" type="text/javascript"></script>
    <link href="../../../content/themes/redmond/jquery-ui-1.8.17.custom.css" rel="stylesheet"
        type="text/css" />
    <script type="text/javascript">

        function validate() {

            //var objRFV1 = document.getElementById("ctl00_CPH2_reqavtf")
            //objRFV1.visible = false;
            //var objRFV1 = $('#ctl00_CPH2_reqavtf');
            //ValidatorEnable(document.getElementById('<%=reqavtf.ClientID%>'), false);
            //alert(objRFV1)
            //objRFV1.attr('enable',false);
            var obj24x7 = document.getElementById("chkAllDays")
            //alert('hi')
            if (obj24x7.checked == false) {
                //alert('hi1')
                var objfromtime = document.getElementById("ctl00_CPH2_txtAF")
                var objtotime = document.getElementById("ctl00_CPH2_txtAT")

                if (objfromtime.value == '') {

                    alert("Please Enter closing from time")

                    return false;
                }
                else {
                    //alert(objfromtime.value);
                    if (objfromtime.value == '00:00') {
                        alert("Please Enter proper closing from time")

                        return false;
                    }
                    else {
                        if (objtotime.value == '') {
                            alert("Please Enter closing to time")
                            return false;
                        }
                        else {
                            if (objtotime.value == '00:00') {
                                alert("Please Enter proper closing to time")
                                return false;
                            }
                            else {

                                if (Page_ClientValidate() == true) { return true; } else { return false; }
                                //return true;
                            }
                        }
                    }
                }

            } else {
                if (Page_ClientValidate() == true) { return true; } else { return false; }
                //alert('hi')
                //return true;
            }


        }
 //added by priyanka 
         function CustomValidator4_ClientValidate(source, args) {
            if (document.getElementById("<%= rdbcasset.ClientID %>").checked || document.getElementById("<%= rdbcassetswap.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }
        function HideDiv(obj) {

            var ckh = $('#chkAllDays').prop('checked');

            var row = $('#divTime');

            // alert(row.style.visibility.toString())

            if (ckh == true) {
                row.hide();
                //var c = $('#ctl00_CPH2_reqavtf');
                //ValidatorEnable(c, false);
                //           alert(row.style.visibility.toString()+"false")
            }
            if (ckh == false) {
                row.show();
                //            alert(row.style.visibility.toString()+"true")
            }
            return true;
        }

        //function to numeric number

        function CheckNumeric(e) {

            if (window.event) // IE 
            {
                if ((e.keyCode < 48 || e.keyCode > 57) & e.keyCode != 8) {
                    event.returnValue = false;
                    return false;

                }
            }
            else { // Fire Fox
                if ((e.which < 48 || e.which > 57) & e.which != 8) {
                    e.preventDefault();
                    return false;

                }
            }
        }





    </script>
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit Machine Details</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <%-- <asp:ScriptManager runat="server" ID="sm1">
    </asp:ScriptManager>--%>
    <script language="javascript" type="text/javascript">
        function closepopup() {
            $find('ConfirmationMessageBox').hide();
        }


        function lbsubmit_onclick() {

        }

        function lbSave_onclick() {

        }

        function lbsubmit_onclick() {

        }

    </script>
    <asp:HiddenField ID="hdnrplpopup" runat="server" />
    <div style="width: 120%; text-align: left">
        <div id="mainDiv">
            <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="lbltitle" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">FLM Branch <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" DataTextField="branchname"
                            DataValueField="branchid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')"><img
                            alt="Add New Flm Branch" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvbranch" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select flm branch" ControlToValidate="ddlbranch" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Cash Branch <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlcachbranch" runat="server" AutoPostBack="True" DataTextField="branchname"
                            DataValueField="branchid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')"><img
                            alt="Add New Cash Branch" src="../../../images/new.gif" border="0"></a><asp:RangeValidator
                                ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                ErrorMessage="Please select cash branch" ControlToValidate="ddlcachbranch" Type="Integer"
                                MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Spoke Location </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlSpokeLoc" runat="server" AutoPostBack="True" DataTextField="spokelocation"
                            DataValueField="spokelocationid" CssClass="fr2">
                        </asp:DropDownList>
                    </td>
                </tr>
                    <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Serviceing Branch <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:DropDownList ID="ddlserviceingbranch" runat="server" AutoPostBack="True"   DataTextField="branchname"
                            DataValueField="servicingbranchid" CssClass="fr2" Enabled="false" >
                        </asp:DropDownList>
                          &nbsp;<%--<a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')">
                          <img alt="Add New Cash Branch" src="../../../images/new.gif" border="0">
                            </a>--%>
                            <asp:RangeValidator
                                ID="Rangevalidator8" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                ErrorMessage="Please select Serviceing Branch" ControlToValidate="ddlserviceingbranch" Type="Integer"
                                MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>

                    </td>
                </tr>

                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Serviceing Branch GST State</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlserviceingbranchGst" runat="server" AutoPostBack="True" DataTextField="statename"
                            DataValueField="stateid" CssClass="fr2" Enabled="false" >
                        </asp:DropDownList>
                    </td>
                </tr>


                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label5" runat="server">ATM Customer Information</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="height: 10px" valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Bill to Customer <font color="red"><b>*</b></font></span>
                    </td>
                    <td style="height: 10px" valign="top">
                        <asp:DropDownList ID="ddlbilltocustomer" runat="server" DataTextField="billtocustomer"
                            AutoPostBack="true" DataValueField="billtocustomerid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<asp:RangeValidator ID="rvbillcst" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select Billing Customer" ControlToValidate="ddlbilltocustomer"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td style="height: 10px" valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Service Customer <font color="red"><b>*</b></font></span>
                    </td>
                    <td style="height: 10px" valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlcust" runat="server" DataTextField="customername" AutoPostBack="true"
                            DataValueField="customerid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../cust/cust/editcustomer.aspx?flg=3&amp;su=')"><img
                            alt="Add New Customer" src="../../../images/new.gif" border="0"></a><asp:RangeValidator
                                ID="rvcust" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select customer"
                                ControlToValidate="ddlcust" Type="Integer" MinimumValue="1" MaximumValue="9999999"
                                EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Switch Network <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlnetwork" runat="server" DataTextField="networkname" DataValueField="networkid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../switch/switch/editnetwork.aspx?flg=3&amp;su=')"><img
                            alt="Add New Billing Customer/Switch Network" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvswitch" runat="server" CssClass="normalTextsmaller" Display="Dynamic"
                            ErrorMessage="Please select Billing Customer/Switch network" ControlToValidate="ddlnetwork"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Customer ATM Id</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtcustatmnumber" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">B.A.ATM Id <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtatmcode" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox><asp:RequiredFieldValidator
                            ID="rfvid" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter atm number"
                            ControlToValidate="txtatmcode"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Address <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtaddress" runat="server" CssClass="fr2" MaxLength="100" TextMode="MultiLine"
                            Width="320" Rows="4"></asp:TextBox><asp:RequiredFieldValidator ID="rfvaddress" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter address"
                                ControlToValidate="txtaddress"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label6" runat="server">ATM Location Information</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Location<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlloc" runat="server" AutoPostBack="True" DataTextField="locationname"
                            DataValueField="locationid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/aloca/editatmlocation.aspx?flg=3&amp;su=')"><img
                            alt="Add New Location" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvloc" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select location" ControlToValidate="ddlloc" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Landmark<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlland" runat="server" AutoPostBack="True" DataTextField="atmlandmarkname"
                            DataValueField="atmlandmarkid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/aland/editatmlandmark.aspx?flg=3&amp;su=')"><img
                            alt="Add New landmark" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvland" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select landmark" ControlToValidate="ddlland" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">City <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlcity" runat="server" DataTextField="cityname" DataValueField="cityid"
                            CssClass="fr2" AutoPostBack="True">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><img
                            alt="Add New City" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvcity" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select city" ControlToValidate="ddlcity" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">State <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlstate" runat="server" DataTextField="statename" DataValueField="stateid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../general/state/editstate.aspx?flg=3&amp;su=')"><img
                            alt="Add New State" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="RangeValidator6" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select state" ControlToValidate="ddlstate"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>

                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">GST State <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:DropDownList ID="ddlGSTState" runat="server" DataTextField="statename" DataValueField="stateid"
                            CssClass="fr2" Enabled="False">
                        </asp:DropDownList>
                       
                        <asp:RangeValidator ID="RangeValidator7" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select GST state" ControlToValidate="ddlGSTState"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>

                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">ATM Site <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <asp:DropDownList ID="ddlsite" runat="server" DataTextField="atmsite" DataValueField="atmsiteid"
                            AutoPostBack="true" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/atmsite/editatmsite.aspx?flg=3&amp;su=')"><img
                            alt="Add New atm site" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvsite" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select site name" ControlToValidate="ddlsite" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Pin Code <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:TextBox ID="txtpincode" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter pin code" ControlToValidate="txtpincode"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">ATM Level </span>
                    </td>
                    <td valign="top">
                        <asp:Label ID="lblatmlevel" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Telephone No. <font color="red"><b></b></font>
                        </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txttelephone" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Fax No. <font color="red"><b></b></font></span>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtfaxno" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Time Zone <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddltimezone" runat="server" DataTextField="timezone" DataValueField="timezoneid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="../../general/timezone/edittimezone.aspx?flg=1"><img alt="Add New Time Zone"
                            src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvtime" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select time zone" ControlToValidate="ddltimezone" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label7" runat="server">Important Information</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Route No<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlroute" runat="server" DataTextField="routeno" DataValueField="routeid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../branch/route/editroute.aspx?flg=3&amp;su=')"><img
                            alt="Add New Route" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvroute" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select route" ControlToValidate="ddlroute" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Dist K.M.from Branch <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtbrdist" runat="server" CssClass="fr2" MaxLength="9"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator28" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter distance" ControlToValidate="txtbrdist"></asp:RequiredFieldValidator><asp:RangeValidator
                                ID="rvbrdist" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter distance greater than 0"
                                ControlToValidate="txtbrdist" Type="Integer" MinimumValue="1" MaximumValue="9999999"
                                EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Nearest Atm and Dist K.M.<font color="red"><b></b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlatm" runat="server" DataTextField="atmnumber" DataValueField="atmid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<asp:TextBox ID="txtdist" runat="server" CssClass="fr2" MaxLength="9"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Grouting Status</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rdbGroutingStatus" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Response Time Zone<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlrzone" runat="server" DataTextField="responsezone" DataValueField="responsezoneid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../cust/custrepzone/editcustresponsezone.aspx?flg=3&amp;su=')"><img
                            alt="Add New Response Zone" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select response zone" ControlToValidate="ddlrzone"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Within Municipal Limit</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rdbmunciplelimit" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">TAT Remarks</span>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txttatremaks" runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"
                            Width="320" Rows="4"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="25%" valign="top">
                        <asp:Label ID="Label3" runat="server" CssClass="normalTextSmallerBold" Text="Open 24x7"></asp:Label>
                    </td>
                    <td bgcolor="#eeeeee">
                        <asp:CheckBox ID="chkAllDays" runat="server" onclick="HideDiv(this);" ClientIDMode="Static" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <div id="divTime" runat="server" clientidmode="Static">
                            <table width="100%">
                                <tr id="rowClosingTime">
                                    <td valign="top" align="left" width="25%">
                                        <asp:Label ID="Label2" runat="server" CssClass="normalTextSmallerBold" Text="Closing Time"></asp:Label><span
                                            class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                                    </td>
                                    <td valign="top">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAF" runat="server" CssClass="normalTextSmallerBold" Text="From : "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAF" runat="server" CssClass="fr2" MaxLength="5" Width="80" Text=" "></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="reqavtf" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter available from time" ControlToValidate="txtAF"
                                                        Text=" "></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="regtxtAF" runat="server" ControlToValidate="txtAF"
                                                        Display="Dynamic" CssClass="normalTextSmaller" ErrorMessage="Please Enter time in proper format"
                                                        ValidationExpression="^((([0]?[1-9]|1[0-2])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?( )?)
|(([0]?[0-9]|1[0-9]|2[0-3])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?))$"></asp:RegularExpressionValidator>
                                                    &nbsp;
                                                    <asp:DropDownList ID="drptime" runat="server">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblAT" runat="server" CssClass="normalTextSmallerBold" Text="To : "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAT" runat="server" CssClass="fr2" MaxLength="5" Width="80"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="reqvtot" Visible="false" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter available To time" ControlToValidate="txtAT"> </asp:RequiredFieldValidator>&nbsp;
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtAT"
                                                        Display="Dynamic" CssClass="normalTextSmaller" ErrorMessage="Please Enter time in proper format"
                                                        ValidationExpression="^((([0]?[1-9]|1[0-2])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?( )?)
|(([0]?[0-9]|1[0-9]|2[0-3])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?))$"></asp:RegularExpressionValidator>
                                                    <asp:DropDownList ID="drpTime2" runat="server">
                                                        <%-- <asp:ListItem Text="AM" Value="1"></asp:ListItem><asp:ListItem Text="PM" Value="2">
 </asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                    <asp:CustomValidator CssClass="normalTextSmaller" runat="server" ID="custValidtxtstarttm"
                                                        OnServerValidate="ServerVal2" Display="None" ErrorMessage="Please select 'from time' in correct format [AM/PM]"
                                                        EnableClientScript="true"> </asp:CustomValidator>
                                                    <asp:CustomValidator CssClass="normalTextSmaller" runat="server" ID="CustomValidator1"
                                                        OnServerValidate="ServerVal3" Display="None" ErrorMessage="Please select 'to time' in correct format [AM/PM]"
                                                        EnableClientScript="true"> </asp:CustomValidator>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblRuleEnabled" runat="server" CssClass="normalTextSmallerBold" Text="Rule Enabled : "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="chkRuleEnabled" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <asp:Label ID="lblreason" runat="server" CssClass="normalTextSmallerBold" Text="Access reason"></asp:Label><span
                            class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlAvreason" runat="server" DataTextField="rejectedreason"
                            DataValueField="rejectedreasonid" CssClass="fr2">
                        </asp:DropDownList>
                        <asp:RangeValidator ID="Rangevalidator4" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select Access Reason" ControlToValidate="ddlAvreason"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">On Site/Off Site <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:RadioButton ID="rbonsite" Text="On Site" runat="server" GroupName="atmsite"
                            CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rboffsite" Text="Off Site" runat="server" GroupName="atmsite"
                            CssClass="normalTextSmallerBold" />
                    </td>
                </tr>
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label8" runat="server">ATM Machine Information</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Atm Manufacturer <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlmanu" runat="server" DataTextField="atmManufacturer" DataValueField="atmManufacturerid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/amanuf/editatmmanufacturer.aspx?flg=3&amp;su=')"><img
                            alt="Add New Atm MAnufacturer" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvmanu" runat="server" CssClass="normalTextsmaller" Display="Dynamic"
                            ErrorMessage="Please select manufacturer" ControlToValidate="ddlmanu" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Technical Company <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddltech" runat="server" DataTextField="techCompanyName" DataValueField="techCompanyid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../techcomp/techcomp/edittechcompany.aspx?flg=3&amp;su=')"><img
                            alt="Add New Technical Company" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvtech" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select technical company" ControlToValidate="ddltech" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Atm Model <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlatmmodel" runat="server" AutoPostBack="True" DataTextField="atmmodel"
                            DataValueField="atmmodelid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/amodel/editatmmodel.aspx?flg=3&amp;su=')"><img
                            alt="Add New Atm Model" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvmodel" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select atm model" ControlToValidate="ddlatmmodel" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Atm Model Series <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlmseries" runat="server" DataTextField="atmseries" DataValueField="atmmodelseriesid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/amsrs/editatmmseries.aspx?flg=3&amp;su=')"><img
                            alt="Add New Model Series" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvseries" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select atm model series" ControlToValidate="ddlmseries"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Machine Sr. Number <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtmsrno" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                            ID="Requiredfieldvalidator20" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please enter machine serial number" ControlToValidate="txtmsrno"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <asp:Label ID="Label4" runat="server" CssClass="normalTextSmallerBold" Text="Tranx Model"></asp:Label><span
                            class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlTranxModel" runat="server" DataTextField="tranxModel" DataValueField="transxModelid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        <asp:RangeValidator ID="Rangevalidator5" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select Tranx Model" ControlToValidate="ddlTranxModel"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Stop Type <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:RadioButtonList CssClass="normalTextSmallerBold" RepeatColumns="4" ID="rbstoptype"
                            runat="server" DataTextField="stoptypename" DataValueField="stoptypeid" AutoPostBack="True">
                        </asp:RadioButtonList>
                    </td>
                </tr>
               <%-- <tr id="rowbnahide" runat="server">
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">BNA Machine Type <font color="red"><b></b></font>
                        </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:RadioButton ID="rdbtnBNAtype1" Text="08 Counter-45 SR" runat="server" GroupName="atmBNA"
                            Checked="true" CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnBNAtype2" Text="06 Counter-45 V" runat="server" GroupName="atmBNA"
                            CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnBNAtype3" Text="11 Counter-11 SR" runat="server" GroupName="atmBNA"
                            CssClass="normalTextSmallerBold" />
                    </td>
                </tr>
                <tr id="rowcrmhide" runat="server">
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">CRM Machine Type <font color="red"><b></b></font>
                        </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:RadioButton ID="rdbtnCRMtyp1" Text="07 Counter-7500 SR" runat="server" GroupName="atmCRM"
                            Checked="true" CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnCRMtyp2" Text="08 Counter-7500 SR" runat="server" GroupName="atmCRM"
                            CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnCRMtyp3" Text="06 Counter-2845 RV" runat="server" GroupName="atmCRM"
                            CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnCRMtyp4" Text="07 Counter-2845 RV" runat="server" GroupName="atmCRM"
                            CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnCRMtyp5" Text="10 Counter-10C" runat="server" GroupName="atmCRM"
                            CssClass="normalTextSmallerBold" />
                    </td>
                </tr>--%>
               

                <tr id="rowbnacrmhide" runat="server">
             
                 <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Machine Type <font color="red"><b></b></font>
                        </span>
                    </td>
                <td valign="top" >
                        <asp:RadioButtonList CssClass="normalTextSmallerBold" RepeatColumns="4" ID="Rblmachinetype"  
                            runat="server" DataTextField="CounterTypeDisplay" DataValueField="CounterTypeValue" AutoPostBack="false" >
                        </asp:RadioButtonList>
                    </td>
                  
                </tr>
                

 <tr>
                 <td>

                 </td>
             </tr>

                <tr id="rowCommonCounter" runat="server">
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">
                            Counter Type <font color="red"><b>*</b></font>
                        </span>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="RblCommonCounter" runat="server" 
                            CssClass="normalTextSmallerBold" RepeatColumns="3" RepeatDirection="Horizontal">
                            <asp:ListItem Text="CommonCounter" Value="CommonCounter"></asp:ListItem>
                            <asp:ListItem Text="CommonCounter_Single" Value="CommonCounter_Single"></asp:ListItem>
                            <asp:ListItem Text="N/A" Value="N/A"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>




                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">UPS At Site</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rdbUpsatsite" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">AC At Site</span>
                    </td>
                    <td valign="top" >
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rdbAcatsite" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">No Of AC at site<font color="red"><b></b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <asp:TextBox ID="txtNo_OF_AC" runat="server" CssClass="fr2" MaxLength="20" onkeypress="CheckNumeric(event);"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter pin code" ControlToValidate="txtpincode"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">UPS Make <font color="red"><b></b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:DropDownList ID="ddlUpsMake" runat="server" DataTextField="upsmakename" DataValueField="upsmakeid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        <%--    &nbsp;<a href="javascript:GetUrl('../../general/state/editstate.aspx?flg=3&amp;su=')"><img
                            alt="Add New State" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="RangeValidator7" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select UPS Make" ControlToValidate="ddlstate" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">UPS Serial Number<font color="red"><b></b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtUPS_SERIAL_NO" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter pin code" ControlToValidate="txtpincode"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Machine Type <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:DropDownList ID="ddlmac" runat="server" DataTextField="atmMachineType" DataValueField="atmMachineTypeid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../atm/amachine/editatmmachinetype.aspx?flg=3&amp;su=')"><img
                            alt="Add New Atm MAchine" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvmac" runat="server" CssClass="normalTextsmaller" Display="Dynamic"
                            ErrorMessage="Please select Atm Machine Type" ControlToValidate="ddlmac" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Alarm Company <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <asp:DropDownList ID="ddlalarmcompany" runat="server" DataTextField="alarmCompanyName"
                            DataValueField="alarmCompanyid" CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../alarmcomp/alarmcomp/editalarmcompany.aspx?flg=3&amp;su=')"><img
                            alt="Add New Alarm Company" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvalarm" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select alarm company" ControlToValidate="ddlalarmcompany"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Alarm <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:RadioButton ID="alarmy" runat="server" Enabled="True" GroupName="radio" Checked="True"
                            Text="Yes" CssClass="normalTextSmallerBold"></asp:RadioButton><asp:RadioButton ID="alarmn"
                                runat="server" GroupName="radio" Text="No" CssClass="normalTextSmallerBold">
                        </asp:RadioButton>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Alert Monitored Call <font color="red"><b></b></font>
                        </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtAlertMonitoredCall" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RangeValidator
                            ID="rvcalls" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter no of calls greater than 1"
                            ControlToValidate="txtAlertMonitoredCall" Type="Integer" MinimumValue="1" MaximumValue="9999999"
                            EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label9" runat="server">ATM Service Information</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Taken Over Date"></asp:Label><span
                            class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:TextBox ID="txtstatusdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                            ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please enter date" ControlToValidate="txtstatusdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper start date Ex. 01/02/2005"
                                ControlToValidate="txtstatusdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">ATM Reason <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <asp:DropDownList ID="ddlreason" runat="server" DataTextField="reason" DataValueField="reasonid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="../../general/timezone/edittimezone.aspx?flg=1"><img alt="Add New ATM Reason"
                            src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select ATM Reason" ControlToValidate="ddlreason"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Feeder Branch"></asp:Label>
                    </td>
                    <td valign="top" >
                        <asp:DropDownList ID="DdlFeederBranch" runat="server" DataTextField="FeederBranchName"
                            DataValueField="FeederBranchId" CssClass="fr2">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Service Group <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top"  bgcolor="#eeeeee" >
                        <asp:DropDownList ID="ddlservice" runat="server" DataTextField="servicegroup" DataValueField="servicegroupid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../servicecode/service/editservice.aspx?flg=3&amp;su=')"><img
                            alt="Add New Service" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvservice" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select service" ControlToValidate="ddlservice" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Sla Type</span>
                    </td>
                    <td valign="top" >
                        <asp:RadioButton ID="RadioButton1" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="sla type" Text="Daily Replenishment/EOD" />
                        &nbsp;
                        <asp:RadioButton ID="RadioButton2" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="sla type" Text="Indent Based" />
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">VIP Site</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rblVipsite" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">DropBox Cheque Pickup</span>
                    </td>
                    <td valign="top" >
                        <asp:RadioButton ID="RadioButton5" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="dbcheque" Text="Yes" />
                        <asp:RadioButton ID="RadioButton6" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="dbcheque" Text="No" />
                    </td>
                </tr>
				 <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Cassette Type<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" >
                        <asp:RadioButton ID="rdbcasset" runat="server" CssClass="normalTextSmallerBold" 
                            GroupName="dbCassette" Text="Add Cash" />
                        <asp:RadioButton ID="rdbcassetswap" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="dbCassette" Text="Cassette Swap" />
                  <asp:CustomValidator ID="CustomValidator4" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please select Cassette Type" ClientValidationFunction="CustomValidator4_ClientValidate"></asp:CustomValidator>

                    </td>
                </tr>
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label11" runat="server">Consumables Details</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Journal printer</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <asp:RadioButton ID="JPDisable" runat="server" CssClass="normalTextSmallerBold" GroupName="JP"
                            Text="Disable" Checked="true" />
                        &nbsp;
                        <asp:RadioButton ID="JPDMP" runat="server" CssClass="normalTextSmallerBold" GroupName="JP"
                            Text="DMP" />
                        &nbsp;
                        <asp:RadioButton ID="JPThermal" runat="server" CssClass="normalTextSmallerBold" GroupName="JP"
                            Text="Thermal" />
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Receipt Printer Type</span>
                    </td>
                    <td valign="top" >
                        <asp:RadioButton ID="RPTDisable" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="RPT" Text="Disable" Checked="true" />
                        &nbsp;
                        <asp:RadioButton ID="RPTDMP" runat="server" CssClass="normalTextSmallerBold" GroupName="RPT"
                            Text="DMP" />
                        &nbsp;
                        <asp:RadioButton ID="RPTThermal" runat="server" CssClass="normalTextSmallerBold"
                            GroupName="RPT" Text="Thermal" />
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Ribbon</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" >
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rdbRibbon" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Depository Option</span>
                    </td>
                    <td valign="top" >
                        <%--  <asp:RadioButton ID="RadioButton3" runat="server" 
                            CssClass="normalTextSmallerBold" GroupName="vip site" Text="Yes" />
                        <asp:RadioButton ID="RadioButton4" runat="server" 
                            CssClass="normalTextSmallerBold" Checked="true" GroupName="vip site" Text="No" />--%>
                        <asp:RadioButtonList ID="rdbDepository" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                            runat="server">
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="Label10" runat="server">Other Infrimation</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Status <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlstatus" runat="server" DataTextField="statusname" DataValueField="statusid"
                            CssClass="fr2" Enabled="False">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../general/status/editstatus.aspx?flg=3&amp;su=')"><img
                            alt="Add New Status" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="rvstatus" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please select status" ControlToValidate="ddlstatus" Type="Integer"
                            MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Within days <font color="red"><b></b></font>
                        </span>
                    </td>
                    <td valign="top" >
                        <asp:TextBox ID="txtwithindays" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RangeValidator
                            ID="rfwithdays" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                            ErrorMessage="Please enter withing days greater than 1" ControlToValidate="txtwithindays"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">ATM Insurance Limit <font color="red"><b></b></font>
                        </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtcashlimit" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        <%--  <asp:RequiredFieldValidator ID="reqtxtatmcashlimit" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtcashlimit"
                        ErrorMessage="Please enter Atm Cash Limit" Display="Dynamic" MaximumValue="9999999" MinimumValue="1"></asp:RequiredFieldValidator>--%>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmallerBold"
                            ControlToValidate="txtcashlimit" ErrorMessage="Cash Limit between 1 to 9900000."
                            ValidationExpression="^[0-9]{0,7}$"> </asp:RegularExpressionValidator><%--^[0-9]*$--%>
                        <asp:RegularExpressionValidator ID="Regulartxtatmcashlimit" runat="server" CssClass="normalTextSmallerBold"
                            ControlToValidate="txtcashlimit" ErrorMessage="Enter only numeric values." ValidationExpression="^[0-9]*$"> </asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">GL Head</span>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtglhead" runat="server" CssClass="fr2" MaxLength="50" TextMode="SingleLine"
                            Width="320"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Is Vaulting</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlIsVaulting" runat="server">
                            <asp:ListItem Text="NA" Value="1" />
                            <asp:ListItem Text="True" Value="2">
                            </asp:ListItem>
                            <asp:ListItem Text="False" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">MSP Account No </span>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtMspAcno" runat="server" CssClass="fr2" MaxLength="25" TextMode="SingleLine"
                            Width="320"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">Remarks</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"
                            Width="320" Rows="4"></asp:TextBox><input id="atmlowerlockid" type="hidden" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerbold">
                            <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerbold">
                            <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                    </td>
                </tr>

                 <tr id="daynorow" runat="server">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label12" runat="server">Days</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label13" runat="server" Width="100">Mon</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label14" runat="server" Width="100">Tue</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label15" runat="server" Width="100">Wed</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label16" runat="server" Width="100">Thur</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label17" runat="server" Width="100">Fri</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label18" runat="server" Width="100">Sat</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label20" runat="server" Width="100">Sun</asp:Label></span>
                    
                </td>
            </tr>
            <tr id="routerow" runat="server">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label19" runat="server">Route<font color="red"><b>*</b></font></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlmon" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <%--<asp:RangeValidator ID="RangeValidator15" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select Mon" ControlToValidate="ddlmon"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>--%>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddltue" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid" >
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlwed" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlthur" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlfri" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid" >
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlsat" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid" >
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                     &nbsp;&nbsp;&nbsp;
                     <asp:DropDownList ID="ddlSun" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid" >
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                     &nbsp;&nbsp;&nbsp;
                     <span class="normalTextSmallerbold">
                    <asp:DropDownList ID="ddlroute1" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    </span>
                     <span class="normalTextSmallerbold">
                        &nbsp;&nbsp;<asp:Button ID="btnapplyroute" runat="server" Text="Apply Route" CausesValidation="false" />
                    </span>
                    
                </td>
            </tr>
            <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                       
                </td>
                <td>
                <asp:Label ID="lblRMsg" runat="server" Font-Size="XX-Small" ForeColor="Red"></asp:Label>
                </td>
            </tr>
                <tr>
                    <td colspan="2">
                        <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                            EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                            DisplayMode="BulletList"></asp:ValidationSummary>
                    </td>
                </tr>
                <tr>
                    <td width="100%" colspan="2">
                        <table cellspacing="2" cellpadding="3" width="100%" border="0">
                            <tr>
                                <td width="24%">
                                    &nbsp;
                                </td>
                                <td valign="top" align="left">
                                    <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                        onclick="return lbsubmit_onclick()">&nbsp;<input id="lbSave" accesskey="E" type="submit"
                                            value="Submit &amp; Exit" name="lbSave" runat="server" onclick="return lbSave_onclick()">&nbsp;<input
                                                id="lbapprove" accesskey="A" type="submit" value="Submit &amp; Approve" name="lbapprove"
                                                runat="server">&nbsp;<input id="btnclose" accesskey="C" type="button" value="Cancel"
                                                    runat="server">
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="normalTextSmaller" align="center" colspan="2">
                        <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" colspan="2">
                        <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>
                    </td>
                </tr>
                <tr>
                    <td valign="top" colspan="2" height="215">
                        <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit : <b>ALT+S ;</b></span>&nbsp;<span
                            class="normalTextsmaller">Submit And Exit : <b>ALT+E ;</b></span>&nbsp;<span class="normalTextsmaller">Submit
                                &amp; Approve : <b>ALT+A ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel :
                                    <b>ALT+C</b></span>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <%-- <div class="modal fade bs-example-modal-lg" id="myModal" tabindex="-1" role="dialog"
        aria-labelledby="myModalLabel" aria-hidden="true" style="width: 500px" data-backdrop="static">
        <div class="modal-dialog" style="width: 480px">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title" id="myModalLabel" align="left" style="font-size: 14px">
                        Alert</h4>
                </div>
                <div class="modal-body" align="left">
                    <asp:Label runat="server" ID="lblpnlrpl" CssClass="normaltextsmallerbold" ForeColor="red"
                        Font-Size="10" Text="VCB entry exists for the corresponding feederbranch. Deleting CBR entry will also delete the VCB entry.</br> Do you still want to delete the CBR entry?"></asp:Label>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">
                        No</button>
                    <asp:Button ID="btnrplyes" class="btn" runat="server" Text="Yes" />
                </div>
            </div>
        </div>
    </div>--%>
    <%-- <div id="dialog-confirm" title="Alert" style="display:none">
        <p>
            <asp:Label runat="server" ID="lblpnlrpl" CssClass="normaltextsmallerbold" ForeColor="red"
                Font-Size="10" Text="VCB entry exists for the corresponding feederbranch. Deleting CBR entry will also delete the VCB entry.</br> Do you still want to delete the CBR entry?"></asp:Label>
            <asp:Button ID="btnrplyes" runat="server" Text="Button" style = "display:none"  />
        </p>
        
    </div>--%>
    <uc1:PopMessageControl ID="PopMessageControl1" PopUpId="InformationForm1" Title="Information"
        OnOkClicked="PopMessageControl1_OkClicked" runat="server">
        <Content>
            <asp:Label runat="server" ID="lblPopMessage"></asp:Label>
            <br />
        </Content>
    </uc1:PopMessageControl>
</asp:Content>
