<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Service" CodeFile="RHAreport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Route Header Analysis&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function validate(ot, km, all, ddlot) {

            var checkot = ot.checked;
            var divot = document.getElementById('<%=divot.ClientID %>');
            var divkm = document.getElementById('<%=divkm.ClientID %>');
            var ddlOperate = document.getElementById('<%=ddlOperator.ClientID %>');
            var divBkm = document.getElementById('<%=divBetKm.ClientID %>');
            var divOpe = document.getElementById('<%=divOp.ClientID %>');
            //alert(ddlOperate.value)
            var divbet = document.getElementById('<%=divbetOT.ClientId %>');
            if (ot.checked == true) {
                divOpe.style.visibility = "visible";
                divOpe.style.position = "absolute";

                if (ddlOperate.value == "6") {
                    divbet.style.visibility = "visible";
                    divbet.style.position = "absolute";
                    divot.style.visibility = "hidden";
                    divot.style.position = "absolute";
                }
                else if (ddlOperate.value !== "6") {
                    divbet.style.visibility = "hidden";
                    divbet.style.position = "absolute";
                    divot.style.visibility = "visible";
                    divot.style.position = "absolute";
                }
                divBkm.style.visibility = "hidden";
                divBkm.style.position = "absolute";
                divkm.style.visibility = "hidden";
                divkm.style.position = "absolute";
            }
            if (km.checked == true) {
                divOpe.style.visibility = "visible";
                divOpe.style.position = "absolute";

                if (ddlOperate.value == "6") {
                    divBkm.style.visibility = "visible";
                    divBkm.style.position = "absolute";
                    divkm.style.visibility = "hidden";
                    divkm.style.position = "absolute";
                }
                else if (ddlOperate.value !== "6") {
                    divBkm.style.visibility = "hidden";
                    divBkm.style.position = "absolute";
                    divkm.style.visibility = "visible";
                    divkm.style.position = "absolute";
                }


                divbet.style.visibility = "hidden";
                divbet.style.position = "absolute";
                divot.style.visibility = "hidden";
                divot.style.position = "absolute";


            }

            if (all.checked == true) {
                divOpe.style.visibility = "hidden";
                divOpe.style.position = "absolute";
                divot.style.visibility = "hidden";
                divkm.style.visibility = "hidden";
                divbet.style.visibility = "hidden";
                divBkm.style.visibility = "hidden";
                divot.style.position = "absolute";
                divkm.style.position = "absolute";
                divbet.style.position = "absolute";
                divBkm.style.position = "absolute";
            }


            if (Page_ClientValidate() == true) {
                return true;
            }
            else {
                return false;
            }

        }
function Valid()
{    
    var startdate1=document.getElementById('<%=txtfromdate.ClientID%>');
    var enddate1=document.getElementById('<%=txttodate.ClientID%>');
              
     // alert(startdate1.value);   
    // alert(enddate1.value);       
   //  return false;
              
    if (startdate1.value == ""  && enddate1.value != "") 
    {   alert("Please Enter Start Date or Remove End Date");      
        return false;
    }
        
    if ( (startdate1.value != "")  && (enddate1.value == "") )
    {
        alert("Please Enter End Date or Remove Start Date");      
        return false;
    }
    
    if ( (startdate1.value != "")  && (enddate1.value != "") )
    {
        //alert(Date.parse(startdate1.value));
        //alert(Date.parse(enddate1.value));
        
   if (Date.parse(startdate1.value) > Date.parse(enddate1.value))
          {
                alert("Please Enter Start Date less then End Date");    
                return false;
          }
  }
}
function validateddl(ot, km, all, ddlop) {
    var ddlOperate = document.getElementById('<%=ddlOperator.ClientID %>')
    var divbet = document.getElementById('<%=divbetOT.ClientId %>')
    var divot = document.getElementById('<%=divot.ClientID %>');
    var divkm = document.getElementById('<%=divkm.ClientID %>');
    var divBkm = document.getElementById('<%=divBetKm.ClientID %>');
    var divOpe = document.getElementById('<%=divOp.ClientID %>');
    divOpe.style.visibility = "visible";
    divOpe.style.position = "absolute";
    if (ddlOperate.value == "6" && ot.checked == true) {

        divot.style.visibility = "hidden";
        divkm.style.visibility = "hidden";
        divbet.style.visibility = "visible";
        divBkm.style.visibility = "hidden";
        divot.style.position = "absolute";
        divkm.style.position = "absolute";
        divbet.style.position = "absolute";
        divBkm.style.position = "absolute";
        //alert(divOpe.style.visibility);

    }
    else if (ddlOperate.value == "6" && km.checked == true) {
        divot.style.visibility = "hidden";
        divkm.style.visibility = "hidden";
        divbet.style.visibility = "hidden";
        divBkm.style.visibility = "visible";
        divot.style.position = "absolute";
        divkm.style.position = "absolute";
        divbet.style.position = "absolute";
        divBkm.style.position = "absolute";
    }
    else if (ddlOperate.value !== "6" && ot.checked == true) {
        divot.style.visibility = "visible";
        divkm.style.visibility = "hidden";
        divbet.style.visibility = "hidden";
        divBkm.style.visibility = "hidden";
        divot.style.position = "absolute";
        divkm.style.position = "absolute";
        divbet.style.position = "absolute";
        divBkm.style.position = "absolute";
    }
    else if (ddlOperate.value !== "6" && km.checked == true) {
        divot.style.visibility = "hidden";
        divkm.style.visibility = "visible";
        divbet.style.visibility = "hidden";
        divBkm.style.visibility = "hidden";
        divot.style.position = "absolute";
        divkm.style.position = "absolute";
        divbet.style.position = "absolute";
        divBkm.style.position = "absolute";
    }
    if (Page_ClientValidate() == true) {
        return true;
    }
    else {
        return false;
    }

}
function CheckTime(at, errmsg) {
    arrive = document.getElementById(at)
    if (arrive.value != "") {

        if (TestString(arrive.value) == false) {
            alert(errmsg)
            arrive.focus()
            return false;
        }
    }
    else {
        return true;
    }
    return true;
}

function TestString(S) {
    return /^([01]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
}

    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Route Header Report</asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
                        </td>
                        <td valign="top" width="62%">
                            <asp:CheckBoxList ID="Chklbranch" runat="server" CssClass="normalTextSmaller" DataTextField="branchname"
                                DataValueField="branchid" RepeatColumns="4">
                            </asp:CheckBoxList>
                        </td>
                        <td valign="left" width="13%">
                            <asp:CheckBox ID="Chkallbranch" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'Chklbranch');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
         <tr>
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Vehicle Type<b></b></font></span>
                        </td>
                        <td valign="top" width="62%" bgcolor="#eeeeee">
                            <asp:CheckBoxList ID="chklVehicle" runat="server" CssClass="normalTextSmaller" DataTextField="vehicleoption"
                                DataValueField="vehicleoptionid" RepeatColumns="5">
                            </asp:CheckBoxList>
                        </td>
                        <td valign="left" width="13%" bgcolor="#eeeeee">
                            <asp:CheckBox ID="chkAllVehicle" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'chklVehicle');"></asp:CheckBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date <font color="red"><b>*</b></font></span></td>
            <td style="height: 21px" valign="top" >
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvfromdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revfromdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txtfromdate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">To Date <font color="red"><b>*</b></font></span></td>
            <td style="height: 21px" valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtodate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txttodate">
                </asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revtodate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txttodate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Report Sort by<font color="red"><b></b></font></span></td>
            <td style="height: 21px" valign="top" >
                <asp:RadioButton ID="rdbot" CssClass="normalTextSmallerBold" GroupName="select" Text="OT"
                    runat="server" />
                <asp:RadioButton ID="rdbkm" CssClass="normalTextSmallerBold" GroupName="select" Text="KM"
                    runat="server" />
                <asp:RadioButton ID="rdball" CssClass="normalTextSmallerBold" GroupName="select"
                    Checked="true" Text="ALL" runat="server" />
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
            </td>
            <td bgcolor="#eeeeee" >
                <table cellpadding="0"  cellspacing="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="12%">
                            <div id="divOp" runat="server" style="visibility: hidden; position: absolute;">
                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                    <tr>
                                        <%--<td valign="top" align="left" width="189">
                                <span class="normalTextSmallerBold">OT<font color="red"><b></b></font></span>
                            </td>--%>
                                        <td style="height: 21px" valign="top" >
                                            <asp:DropDownList ID="ddlOperator" runat="server" CssClass="fr2">
                                                <asp:ListItem Text=">" Value="1" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="<" Value="2"></asp:ListItem>
                                                <asp:ListItem Text=">&#61;" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="<&#61;" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="=" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="Between" Value="6"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                        <td align="left" style="height: 21px" valign="top" width="88%">
                            <div id="divot" runat="server" style="visibility: hidden; position: absolute;">
                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                    <tr>
                                        <%--<td valign="top" align="left" width="267">
                                <span class="normalTextSmallerbold">
                                    <asp:Label ID="Label1" runat="server">OT</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                            </td>--%>
                                        <td valign="top">
                                            <span class="normalTextSmallerBold">HH:MM</span>
                                            <asp:TextBox ID="txtfromtime" runat="server" CssClass="fr2"></asp:TextBox>
                                            <%--<asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtfromtime" CssClass="normalTextSmaller"
                                                runat="server" Display="Dynamic" ErrorMessage="Please Enter Proper Time HH:MM"
                                                ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
                                            </asp:RegularExpressionValidator>--%>
                                            <%--<asp:DropDownList ID="ddlhr" runat="server" CssClass="fr2">
                                </asp:DropDownList>
                                &nbsp; <span class="normalTextSmallerBold">Mins.</span>
                                <asp:DropDownList ID="ddlmin" runat="server" CssClass="fr2">
                                </asp:DropDownList>--%>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="divkm" runat="server" style="visibility: hidden; position: absolute;">
                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                    <tr>
                                        <%--<td valign="top" align="left" width="267">
                                <span class="normalTextSmallerBold">KM<font color="red"><b></b></font></span>
                            </td>--%>
                                        <td style="height: 21px" valign="top">
                                            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
                                            <asp:RangeValidator ID="rvtxtkm" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                                ControlToValidate="txtkm" MinimumValue="0" MaximumValue="99999" ErrorMessage="Enter Proper KM"
                                                Type="Integer" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="divBetKm" runat="server" style="visibility: hidden; position: absolute;">
                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                    <tr>
                                        <%-- <td valign="top" align="left" width="267">
                                <span class="normalTextSmallerBold">KM<font color="red"><b></b></font></span>
                            </td>--%>
                                        <td style="height: 21px" valign="top">
                                            <span class="normalTextSmallerBold">From <font color="red"><b></b></font></span>
                                            <asp:TextBox ID="txtKmFrom" runat="server" CssClass="fr2"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator1" runat="server" CssClass="normalTextSmaller"
                                                Display="Dynamic" ControlToValidate="txtKmFrom" MinimumValue="0" MaximumValue="99999"
                                                ErrorMessage="Enter Proper KM" Type="Integer" />
                                            <span class="normalTextSmallerBold">To <font color="red"><b></b></font></span>
                                            <asp:TextBox ID="txtKmTo" runat="server" CssClass="fr2"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator2" runat="server" CssClass="normalTextSmaller"
                                                Display="Dynamic" ControlToValidate="txtKmTo" MinimumValue="0" MaximumValue="99999"
                                                ErrorMessage="Enter Proper KM" Type="Integer" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="divbetOT" runat="server" style="visibility: hidden; position: absolute;">
                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                    <tr>
                                        <%--<td valign="top" align="left" width="267">
                                <span class="normalTextSmallerbold">
                                    <asp:Label ID="Label2" runat="server">OT</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                            </td>--%>
                                        <td valign="top" style="height: 21px">
                                            <span class="normalTextSmallerBold">From </span>
                                            <asp:TextBox ID="txtBetFrom" runat="server" CssClass="fr2"></asp:TextBox>
                                            <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtBetFrom"
                                                CssClass="normalTextSmaller" runat="server" Display="Dynamic" ErrorMessage="Please Enter Proper Time HH:MM"
                                                ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
                                            </asp:RegularExpressionValidator>--%>
                                            <span class="normalTextSmallerBold">To </span>
                                            <asp:TextBox ID="txtBetTo" runat="server" CssClass="fr2"></asp:TextBox>
                                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="txtBetTo"
                                                CssClass="normalTextSmaller" runat="server" Display="Dynamic" ErrorMessage="Please Enter Proper Time HH:MM"
                                                ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
                                            </asp:RegularExpressionValidator>--%>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" colspan="3">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Type<font color="red"><b></b></font></span>
            </td>
            <td style="height: 21px" valign="top"  >
                <asp:RadioButton ID="rdbExceed" CssClass="normalTextSmallerBold" GroupName="Type"
                    Text="Exceed" runat="server" />
                <asp:RadioButton ID="rdbNotExceed" CssClass="normalTextSmallerBold" GroupName="Type"
                    Text="NotExceed" runat="server" />
                <asp:RadioButton ID="rdbENEAll" CssClass="normalTextSmallerBold" GroupName="Type"
                    Checked="true" Text="ALL" runat="server" />
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Report Type</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>Excel</asp:ListItem>
                </asp:DropDownList>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
