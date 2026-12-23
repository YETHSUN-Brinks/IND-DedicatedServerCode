<%@ Page Language="VB" AutoEventWireup="false" CodeFile="edithrdetail.aspx.vb" Inherits="BASS.edithrdetail" %>

<%@ Register TagPrefix="BA" TagName="HrStop" Src="~/UserControls/HrStop.ascx" %>
<%@ Register TagPrefix="BA" TagName="ATM" Src="~/UserControls/HrAtm.ascx" %>
<%@ Register TagPrefix="BA" TagName="CRM" Src="~/UserControls/HrCRM.ascx" %>
<%@ Register TagPrefix="BA" TagName="IAC" Src="~/UserControls/HrIACDelivery.ascx" %>
<%@ Register TagPrefix="BA" TagName="IACPickup" Src="~/UserControls/HrIACPickup.ascx" %>
<%@ Register TagPrefix="BA" TagName="BNA" Src="~/UserControls/HrBNA.ascx" %>

<%@ Register TagPrefix="BA" TagName="Burial" Src="~/UserControls/HrBurial.ascx" %>




<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link id="LINK1" href="../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <title>Historical Ad Hoc Run </title>
    <script language="javascript" type="text/javascript" src="JSFile.js"></script>
    <script language="javascript" type="text/javascript">
        function GetSearach() {
            //alert("Hi");        
//            BillCustomerid = document.getElementById("hidBillCustid").value;
//            Customerid = document.getElementById("hidCustid").value;
//            StopNameid = document.getElementById("HidStopId").value;
//            SiteNameid = document.getElementById("HidSiteName").value;
//            Atmid = document.getElementById("HidAtmid").value;

//            //alert(BillCustomerid);
//            if (parseInt(BillCustomerid) == 0) {
//                //alert(StopNameid);
//                if (parseInt(Customerid) == 0) {
//                    //alert(StopNameid);
//                    if (parseInt(StopNameid) == 0) {
//                        //alert(SiteNameid);
//                        if (parseInt(SiteNameid) == 0) {
//                            //alert(SiteNameid);
//                            if (parseInt(Atmid) == 0) {
//                                alert("Please Select 1 Criteria");
//                                return false;
//                            }
//                            else
//                            { return true; }
//                        }
//                        //	                                else
//                        //	                                {return true;}	        
//                    }
//                    //	                        else
//                    //	                        {return true;}	        
//                }
//                //	                else
//                //	                {return true;}	        	                
//            }
//            //	    else
//            //	        {return true;}	        
        }

        function getconfirmDelete(atm) {
            if (confirm("Do you want to Delete " + atm + " Call ?") == true)
                return true;
            else
                return false;
        }

        function CheckTime(at, errmsg) {
            arrive = document.getElementById(at)
            if (TestString(arrive.value) == false) {
                alert(errmsg)
                arrive.focus()
                return false;
            }
            return true;
        }

        function TestString(S) {
            return /^([01]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
        }

        function WebDropDown_Focus(sender, eventArgs) {
            sender._elements["Input"].selectionStart = 0;
            sender._elements["Input"].selectionEnd = sender._elements["Input"].value.length;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table width="100%" border="0" cellpadding="0" cellspacing="5">
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" width="100%" style="height: 92px">
                    <table cellspacing="2" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Branch</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                <asp:Label ID="lblbranchid" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                <asp:Label ID="LblAtm1" Visible="false" runat="server"></asp:Label>
                                <asp:Label ID="LblAtm2" Visible="false" runat="server"></asp:Label>
                                <asp:HiddenField ID="hidruntypeid" Value="0" runat="server" />
                                 <asp:HiddenField ID="HdnBranchid" Value="0" runat="server" />
                                  <asp:Label ID="lblDailyrunid" Style="display:none;"  runat="server"></asp:Label>
                                 <asp:Label ID="lblStartTime" Style="display:none;"  runat="server"></asp:Label>
                               
                            </td>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Run Number </span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblruno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Run Date</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Route</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblroute" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%" style="height: 20px">
                                <span class="normalTextSmallerBold">Route Start Date Time</span>
                            </td>
                            <td valign="top" align="left" width="25%" style="height: 20px">
                                <asp:Label ID="txtstartdate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                <asp:Label ID="txtstarttime" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="25%" style="height: 20px">
                                <span class="normalTextSmallerBold">Route Stop Date Time</span>
                            </td>
                            <td valign="top" align="left" width="25%" style="height: 20px">
                                <asp:Label ID="txtstopdate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                <asp:Label ID="txtstoptime" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Run Start K.M.</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblstartkm" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Run Stop K.M.</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblstopkm" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle No</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblvehicleno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                <asp:Label ID="lblvehicleid" runat="server" Visible="false" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle Type</span>
                            </td>
                            <td valign="top" align="left" width="25%">
                                <asp:Label ID="lblvehicletype" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <table cellspacing="2" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td class="smlheading" valign="top" width="30%">
                                Billing Customer
                            </td>
                            <td class="smlheading" valign="top" width="30%">
                                Customer
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <div id="DivAutoCompleteCategory1" runat="server" style="background-color: #ffffff;
                                    left: 18PX; top: 180PX; position: absolute; overflow: auto;" align="left">
                                </div>
                                <ig:WebDropDown ID="ddlBilltoCust" runat="server" TextField="billtocustomer" ValueField="billtocustomerid"
                                    Width="150px" AutoFilterQueryType="Contains" EnableAutoFiltering="Client" AutoSelectOnMatch="false"
                                    AutoPostBack="false" AutoPostBackFlags-ValueChanged="Off" AutoPostBackFlags-SelectionChanged="On" >                                    
                                        <DropDownItemBinding TextField="billtocustomer" ValueField="billtocustomerid"></DropDownItemBinding>
                                        <ClientEvents Focus="WebDropDown_Focus" />
                                </ig:WebDropDown>
                            </td>
                            <td valign="top" width="30%">
                                <div id="DivCustomer" runat="server" style="background-color: #ffffff; left: 305PX;
                                    top: 180PX; overflow: auto; position: absolute" align="left">
                                </div>
                                 <ig:WebDropDown ID="ddlCustomer" runat="server" TextField="customername" ValueField="customerid"
                                    Width="150px" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"  AutoSelectOnMatch="false"
                                    AutoPostBack="false" AutoPostBackFlags-ValueChanged="Off" AutoPostBackFlags-SelectionChanged="On">       
                                    <ClientEvents Focus="WebDropDown_Focus" />                             
                                </ig:WebDropDown>
                            </td>
                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="30%">
                                Stop Name
                            </td>
                            <td class="smlheading" valign="top" width="30%">
                                Atm Number
                            </td>
                            <td class="smlheading" valign="top" width="30%">
                                Site Name
                            </td>
                            <td class="smlheading" valign="top" width="10%">
                                <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <div id="DivStopName" runat="server" style="background-color: #ffffff; left: 18PX;
                                    top: 220PX; overflow: auto; position: absolute" align="left">
                                </div>
                                  <ig:WebDropDown ID="ddlstop" runat="server" TextField="stopname" ValueField="stopid"
                                    Width="150px" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"  AutoSelectOnMatch="false">   
                                    <ClientEvents Focus="WebDropDown_Focus" />                                  
                                </ig:WebDropDown>
                            </td>
                            <td valign="top" width="30%">
                                <div id="DivAtm" runat="server" style="background-color: #ffffff; left: 305PX; top: 220PX;
                                    overflow: auto; position: absolute" align="left">
                                </div>
                                 <ig:WebDropDown ID="ddlatmnumber" runat="server" TextField="atmnumber" ValueField="atmid"
                                    Width="150px" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"  AutoSelectOnMatch="false">      
                                    <ClientEvents Focus="WebDropDown_Focus" />                               
                                </ig:WebDropDown>
                            </td>
                            <td valign="top" width="30%">
                                <div id="DivSiteName" runat="server" style="background-color: #ffffff; left: 589PX;
                                    top: 220PX; overflow: auto; position: absolute" align="left">
                                </div>
                                  <ig:WebDropDown ID="ddlsite" runat="server" TextField="atmsite" ValueField="atmsiteid"
                                    Width="150px" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"  AutoSelectOnMatch="false">                                    
                                            <DropDownItemBinding TextField="atmsite" ValueField="atmsiteid"></DropDownItemBinding>
                                            <ClientEvents Focus="WebDropDown_Focus" /> 
                                </ig:WebDropDown>
                            </td>
                            <td valign="top" width="10%">
                                <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" ImageUrl="../../images/search1.gif"
                                    AlternateText="Search"></asp:ImageButton>
                                <asp:Label ID="LblQuery" Visible="false" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td valign="top" width="100%">
                    <table cellspacing="2" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td valign="top" class="tan-borderBlack" width="40%">
                                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                    <tr>
                                        <td valign="top" height="345">
                                            <asp:Repeater ID="rptrrsatm" runat="server">
                                                <HeaderTemplate>
                                                    <table cellspacing="1" border="0" cellpadding="0" width="100%">
                                                        <tr>
                                                            <td bgcolor="#e1e1e1" align="left" width="13%">
                                                                <span class="normalTextSmallerBold">Select</span>
                                                            </td>
                                                            <td bgcolor="#e1e1e1" align="left" width="25%">
                                                                <span class="normalTextSmallerBold">Atm Id/ Stop</span>
                                                            </td>
                                                            <td bgcolor="#e1e1e1" align="left" width="30%">
                                                                <span class="normalTextSmallerBold">Atm Site/ Stop Name</span>
                                                            </td>
                                                            <td bgcolor="#e1e1e1" align="left" width="62%">
                                                                <span class="normalTextSmallerBold">BilltoCustomer</span>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table cellspacing="1" border="0" cellpadding="1" width="100%">
                                                        <tr>
                                                            <td bgcolor="white" align="left" width="13%">
                                                                <asp:Button ID="BtnAdd" CausesValidation="false" ToolTip="Add" CommandName="Add"
                                                                    runat="server" Text="Add" />
                                                                <asp:Label ID="LblAtmStopId" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "id")%>'></asp:Label>
                                                                <asp:Label ID="LblServiceGroupId" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "serviceid")%>'></asp:Label>
                                                                <asp:Label ID="Lbllocktypeid" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "locktypeid")%>'></asp:Label>
                                                                <asp:Label ID="LblDBAtmStopID" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmid")%>'></asp:Label>
                                                                <asp:Label ID="LblStopTypeId" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>'></asp:Label>
                                                                <asp:Label ID="lbloperator" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "operator")%>'></asp:Label>
                                                                <asp:Label Visible="False" ID="lblstatus" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statusid")%>'
                                                                    runat="server" />
                                                                <%--  <asp:Label Visible="False" ID="lblisamtrequired" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isamtrequired")%>'
                                                            runat="server" />
                                                                --%>
                                                            </td>
                                                            <td bgcolor="white" align="left" width="25%">
                                                                <asp:Label ID="Atmnumber" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                                                    CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                            </td>
                                                            <td bgcolor="white" align="left" width="30%">
                                                                <asp:Label ID="AtmSite" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmsite")%>'
                                                                    CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                            </td>
                                                            <td bgcolor="white" align="left" width="62%">
                                                                <asp:Label ID="Billtocustomer" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                                                    CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                                <AlternatingItemTemplate>
                                                    <table cellspacing="1" border="0" cellpadding="1" width="100%">
                                                        <tr>
                                                            <td bgcolor="#e1e1e1" align="left" width="13%">
                                                                <asp:Button ID="BtnAdd" ToolTip="Add" CausesValidation="false" CommandName="Add"
                                                                    runat="server" Text="Add" />
                                                                <asp:Label ID="LblAtmStopId" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "id")%>'></asp:Label>
                                                                <asp:Label ID="LblServiceGroupId" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "serviceid")%>'></asp:Label>
                                                                <asp:Label ID="Lbllocktypeid" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "locktypeid")%>'></asp:Label>
                                                                <asp:Label ID="LblDBAtmStopID" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmid")%>'></asp:Label>
                                                                <asp:Label ID="LblStopTypeId" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>'></asp:Label>
                                                                <asp:Label ID="lbloperator" Visible="false" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "operator")%>'></asp:Label>
                                                            </td>
                                                            <td bgcolor="#e1e1e1" align="left" width="25%">
                                                                <asp:Label ID="Atmnumber" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                                                    CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                            </td>
                                                            <td bgcolor="#e1e1e1" align="left" width="30%">
                                                                <asp:Label ID="AtmSite" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmsite")%>'
                                                                    CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                            </td>
                                                            <td bgcolor="#e1e1e1" align="left" width="62%">
                                                                <asp:Label ID="Billtocustomer" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                                                    CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    </ItemTemplate>
                                                </AlternatingItemTemplate>
                                            </asp:Repeater>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                                <tr>
                                                    <td width="10%" colspan="5">
                                                        &nbsp;
                                                    </td>
                                                    <td width="60%">
                                                        <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                                    </td>
                                                    <td width="40%" align="right">
                                                        <asp:DropDownList ID="ddlpages" Visible="false" runat="server" AutoPostBack="True">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="60%" valign="top">
                                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                    <BA:ATM ID="ATM" runat="server" Visible="false" />
                                    <BA:CRM ID="CRM" runat="server" Visible="false" />
                                    <BA:HrStop ID="HrStop" runat="server" Visible="false" />
                                    <BA:IAC ID="IAC" runat="server" Visible="false" />
                                    <BA:IACPickup ID="IACPickup" runat="server" Visible="false" />
                                    <BA:BNA ID="BNA" runat="server" Visible="false" />
                                    <BA:Burial ID="Burial" runat="server" Visible="false" />
                                    <asp:Label ID="LblStopStatus" CssClass="normaltextsmaller" ForeColor="red" Text="The Stop or Atm is Cancel By "
                                        runat="server" Font-Size="Medium" Visible="false"></asp:Label>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td align="right" colspan="2" class="normalTextSmaller" height="0">
                    <font color="red">*&nbsp;Figures in Lacs.</font>
                </td>
            </tr>
            <tr>
                <td valign="top" width="100%">
                    <asp:Repeater ID="RptAtms" runat="server">
                        <HeaderTemplate>
                            <table cellspacing="1" border="0" cellpadding="0" width="100%">
                                <tr>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <span class="normalTextSmallerBold">Edit</span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="13%">
                                        <span class="normalTextSmallerBold">ATM \ Stop </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="15%">
                                        <span class="normalTextSmallerBold">Billing Customer </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="15%">
                                        <span class="normalTextSmallerBold">Service Customer </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="8%">
                                        <span class="normalTextSmallerBold">Arr Time</span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="8%">
                                        <span class="normalTextSmallerBold">Dept Time</span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="6%">
                                        <span class="normalTextSmallerBold">Km </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="10%">
                                        <span class="normalTextSmallerBold">Service </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <span class="normalTextSmallerBold">Swap Amt</span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <span class="normalTextSmallerBold">Repl Amt </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <span class="normalTextSmallerBold">Atm Amt </span>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <span class="normalTextSmallerBold">P. Value</span>
                                    </td>
                                </tr>
                            </table>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <table cellspacing="1" border="0" cellpadding="1" width="100%">
                                <tr>
                                    <td bgcolor="white" align="left" width="5%">
                                        <asp:ImageButton ID="ibedit" Visible="true" ToolTip="Edit" CausesValidation="false"
                                            CommandName="Edit" runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:ImageButton>
                                        <asp:ImageButton ID="ImgDelete" Visible="true" ToolTip="Delete" CausesValidation="false"
                                            CommandName="Delete" runat="server" ImageUrl="../../images/icon-delete.gif">
                                        </asp:ImageButton>
                                        <asp:Label ID="Lbldailyrunatmid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'></asp:Label>
                                        <asp:Label ID="LblStoptypeid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stoptypeid")%>'></asp:Label>
                                        <asp:Label ID="lbloprresult" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.oprresult")%>'></asp:Label>
                                        <asp:Label ID="lblqty" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.quantity")%>'></asp:Label>
                                        <asp:Label ID="lblcomodity" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.comodity")%>'> </asp:Label>
                                        <asp:Label ID="lblserid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.servicetypeid")%>'></asp:Label>
                                        <asp:Label ID="lblatmoffid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer1id")%>'
                                            Visible="false" runat="server"></asp:Label>
                                        <asp:Label ID="lblgroupid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.servicegroupid")%>'></asp:Label>
                                        <asp:Label ID="lblu" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.upperlockid")%>'></asp:Label>
                                        <asp:Label ID="lblarivaltime" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "arrivaltime") %>'
                                            runat="server"></asp:Label>
                                        <asp:Label ID="lblDeptTime" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "departuretime") %>'
                                            runat="server"></asp:Label>
                                        <asp:Label ID="Lblatmofficer2id" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer2id") %>'
                                            runat="server"></asp:Label>
                                        <asp:Label ID="Lblatmsite" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmsite") %>'
                                            runat="server"></asp:Label>
                                        <asp:CheckBox ID="cbcounted" Visible="false" runat="server" Enabled="False" Checked='<%# DataBinder.Eval(Container, "DataItem.iscounted")%>'
                                            CssClass="fr2"></asp:CheckBox>
                                        <asp:Label ID="lbloperator" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.operator")%>'> </asp:Label>
                                        <asp:Label ID="LblAtmStopId" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'> </asp:Label>
                                        <asp:Label ID="lblbilltocustomer" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'> </asp:Label>
                                        <asp:Label ID="lblshipmenttypeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.shipmenttypeid")%>'> </asp:Label>
                                        <asp:Label ID="lblcomodityid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.comodityid")%>'> </asp:Label>
                                        <asp:Label ID="lblstatusid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'> </asp:Label>
                                       
                                       <asp:Label ID="lblpaymentmodeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.paymentmodeid")%>'> </asp:Label>
                                       <asp:Label ID="lblvendorid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.vendorid")%>'> </asp:Label>
                                       <asp:Label ID="lblcouponno" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.couponno")%>'> </asp:Label>
                                       <asp:Label ID="lblfueltypeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fueltypeid")%>'> </asp:Label>
                                       <asp:Label ID="lblfuelsubtypeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fuelsubtypeid")%>'> </asp:Label>
                                       <asp:Label ID="lblfuelunitid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fuelunitid")%>'> </asp:Label>
                                       <asp:Label ID="lblfuelrate" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fuelrate")%>'> </asp:Label>
                                       <asp:Label ID="lblparcelvalue" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.parcelvalue")%>'> </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="13%">
                                        <asp:Label ID="lblatmno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="15%">
                                        <asp:Label ID="lblbilltocustomer1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="15%">
                                        <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="8%">
                                        <asp:Label ID="LblArriv" CssClass="normalTextSmaller" runat="server" Text='<%#GetDateTime(DataBinder.Eval(Container, "DataItem.arrivaltime")) %>'></asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="8%">
                                        <asp:Label ID="dept" CssClass="normalTextSmaller" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.departuretime"))%>'></asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="6%">
                                        <asp:Label ID="lblkilom" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.km")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="10%">
                                        <asp:Label ID="lblser" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="5%">
                                        <asp:Label ID="lblSwpAmt" CssClass="normalTextSmaller" runat="server" Text='<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container, "DataItem.swapamount")))%>'></asp:Label>
                                        <asp:Label ID="lblSwpAmtWithLacs" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.swapamount")%>'></asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="5%">
                                        <asp:Label ID="lblRepAmt" CssClass="normalTextSmaller" runat="server" Text='<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container, "DataItem.repleamount")))%>'></asp:Label>
                                        <asp:Label ID="lblRepAmtWithLacs" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.repleamount")%>'></asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="5%">
                                        <asp:Label ID="lbldramt" CssClass="normalTextSmaller" Text='&nbsp;<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container.DataItem, "atmamount")))%>'
                                            Visible="true" runat="server"></asp:Label>
                                        <asp:Label ID="lbldramtWithLacs" Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmamount")%>'
                                            runat="server"></asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="5%">
                                        <asp:Label ID="lblpvalue" CssClass="normalTextSmaller" runat="server" Text='<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container, "DataItem.parcelvalue")))%>'></asp:Label>
                                        <asp:Label ID="lblpvalueWithLacs" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.parcelvalue")%>'
                                            Visible="false"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>
                        <AlternatingItemTemplate>
                            <table cellspacing="1" border="0" cellpadding="1" width="100%">
                                <tr>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <asp:ImageButton ID="ibedit" ToolTip="Edit" Visible="true" CausesValidation="false"
                                            CommandName="Edit" runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:ImageButton>
                                        <asp:ImageButton ID="ImgDelete" ToolTip="Delete" Visible="true" CausesValidation="false"
                                            CommandName="Delete" runat="server" ImageUrl="../../images/icon-delete.gif">
                                        </asp:ImageButton>
                                        <asp:Label ID="Lbldailyrunatmid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'></asp:Label>
                                        <asp:Label ID="LblStoptypeid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stoptypeid")%>'></asp:Label>
                                        <asp:Label ID="lbloprresult" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.oprresult")%>'></asp:Label>
                                        <asp:Label ID="lblqty" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.quantity")%>'></asp:Label>
                                        <asp:Label ID="lblcomodity" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.comodityid")%>'> </asp:Label>
                                        <asp:Label ID="lblserid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.servicetypeid")%>'></asp:Label>
                                        <asp:Label ID="lblatmoffid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer1id")%>'
                                            Visible="false" runat="server"></asp:Label>
                                        <asp:Label ID="lblgroupid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.servicegroupid")%>'></asp:Label>
                                        <asp:Label ID="lblu" Visible="False" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.upperlockid")%>'></asp:Label>
                                        <asp:Label ID="lblarivaltime" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "arrivaltime") %>'
                                            runat="server"></asp:Label>
                                        <asp:Label ID="lblDeptTime" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "departuretime") %>'
                                            runat="server"></asp:Label>
                                        <asp:Label ID="Lblatmofficer2id" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer2id") %>'
                                            runat="server"></asp:Label>
                                        <asp:Label ID="Lblatmsite" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmsite") %>'
                                            runat="server"></asp:Label>
                                        <asp:CheckBox ID="cbcounted" Visible="false" runat="server" Enabled="False" Checked='<%# DataBinder.Eval(Container, "DataItem.iscounted")%>'
                                            CssClass="fr2"></asp:CheckBox>
                                        <asp:Label ID="lbloperator" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.operator")%>'> </asp:Label>
                                        <asp:Label ID="LblAtmStopId" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'> </asp:Label>
                                        <asp:Label ID="lblbilltocustomer" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'> </asp:Label>
                                        <asp:Label ID="lblshipmenttypeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.shipmenttypeid")%>'> </asp:Label>
                                        <asp:Label ID="lblcomodityid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.comodityid")%>'> </asp:Label>
                                        <asp:Label ID="lblstatusid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'> </asp:Label>

                                        <asp:Label ID="lblpaymentmodeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.paymentmodeid")%>'> </asp:Label>
                                       <asp:Label ID="lblvendorid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.vendorid")%>'> </asp:Label>
                                       <asp:Label ID="lblcouponno" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.couponno")%>'> </asp:Label>
                                       <asp:Label ID="lblfueltypeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fueltypeid")%>'> </asp:Label>
                                       <asp:Label ID="lblfuelsubtypeid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fuelsubtypeid")%>'> </asp:Label>
                                       <asp:Label ID="lblfuelunitid" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fuelunitid")%>'> </asp:Label>
                                       <asp:Label ID="lblfuelrate" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.fuelrate")%>'> </asp:Label>
                                       <asp:Label ID="lblparcelvalue" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.parcelvalue")%>'> </asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="13%">
                                        <asp:Label ID="lblatmno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="15%">
                                        <asp:Label ID="lblbilltocustomer1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="white" align="left" width="15%">
                                        <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="8%">
                                        <asp:Label ID="LblArriv" CssClass="normalTextSmaller" runat="server" Text='<%#GetDateTime(DataBinder.Eval(Container, "DataItem.arrivaltime")) %>'></asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="8%">
                                        <asp:Label ID="dept" CssClass="normalTextSmaller" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.departuretime"))%>'></asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="6%">
                                        <asp:Label ID="lblkilom" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.km")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="10%">
                                        <asp:Label ID="lblser" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'>
                                        </asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <asp:Label ID="lblSwpAmt" CssClass="normalTextSmaller" runat="server" Text='<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container, "DataItem.swapamount")))%>'></asp:Label>
                                        <asp:Label ID="lblSwpAmtWithLacs" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.swapamount")%>'></asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <asp:Label ID="lblRepAmt" CssClass="normalTextSmaller" runat="server" Text='<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container, "DataItem.repleamount")))%>'></asp:Label>
                                        <asp:Label ID="lblRepAmtWithLacs" Visible="false" CssClass="normalTextSmaller" runat="server"
                                            Text='<%# DataBinder.Eval(Container, "DataItem.repleamount")%>'></asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <asp:Label ID="lbldramt" CssClass="normalTextSmaller" Text='&nbsp;<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container.DataItem, "atmamount")))%>'
                                            Visible="true" runat="server"></asp:Label>
                                        <asp:Label ID="lbldramtWithLacs" Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmamount")%>'
                                            runat="server"></asp:Label>
                                    </td>
                                    <td bgcolor="#e1e1e1" align="left" width="5%">
                                        <asp:Label ID="lblpvalue" CssClass="normalTextSmaller" runat="server" Text='<%# string.Format("{0:n2}",DivedByLacs(DataBinder.Eval(Container, "DataItem.parcelvalue")))%>'> </asp:Label>
                                        <asp:Label ID="lblpvalueWithLacs" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.parcelvalue")%>'
                                            Visible="false"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </AlternatingItemTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td height="5" align="center">
                </td>
            </tr>
        </table>
        <table cellspacing="2" cellpadding="1" width="100%" border="0">
            <tr align="center">
                <td align="center">
                    <input onclick="javascript:window.close();" type="button" value="Close" id="Button1" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
