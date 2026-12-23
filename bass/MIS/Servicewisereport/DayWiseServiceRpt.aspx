<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.DayWiseService" CodeFile="DayWiseServiceRpt.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Daywise Service Report&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
  

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Daywise Service Report</asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr height="150PX" >
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
                        </td>
                        <td valign="top" width="65%">
                            <div runat="server" id="Div1" style="overflow: auto; position: absolute; height: 140px;
                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                            width: 515px; border-bottom: black 1px solid; background-color: transparent;">
                            <asp:CheckBoxList ID="Chklbranch" runat="server" CssClass="normalTextSmaller" DataTextField="branchname"
                                DataValueField="branchid" RepeatColumns="4">
                            </asp:CheckBoxList>
                            </div>
                        </td>
                        <td valign="top" width="10%">
                            <asp:CheckBox ID="Chkallbranch" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'Chklbranch');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        
        <tr height="150PX" >
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Service Customer</span>
                        </td>
                        <td valign="middle" width="65%">
                        <table border="0" width="100%" cellspacing="0"   cellpadding="0">
                        <tr >
                            <td width="75%">
                                <div runat="server" id="d1" style="overflow: auto; position: absolute; height: 140px;
                                border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                width: 515px; border-bottom: black 1px solid; background-color: #eeeeee;">
                               <asp:CheckBoxList ID="ckcustomer" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                               RepeatColumns="3" DataValueField="customerid" DataTextField="customername">                           
                               </asp:CheckBoxList>
                               </div>
                               </td>
                           </tr>
                           </table>
                        </td>
                        <td valign="top"  width="10%" >
                            <asp:CheckBox ID="CheckBox1" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'ckcustomer');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        
        <%--<New Changs Start  bgcolor="#eeeeee">--%>
        
        <%--<Service Group>--%>
        
         <tr height="150PX" >
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Service Group</span>
                        </td>
                        <td valign="middle" width="65%">
                        <table border="0" width="100%" cellspacing="0"   cellpadding="0">
                        <tr >
                            <td width="75%">
                                <div runat="server" id="Div2" style="overflow: auto; position: absolute; height: 110px;
                                border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                width: 515px; border-bottom: black 1px solid; ">
                               <asp:CheckBoxList ID="ChkServiceGroup" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                               RepeatColumns="3" DataValueField="servicegroupid" DataTextField="servicegroup" AutoPostBack="true">                           
                               </asp:CheckBoxList>
                               </div>
                               </td>
                           </tr>
                           </table>
                        </td>
                        <td valign="top"  width="10%" >
                            <asp:CheckBox ID="ChkServiceGroupSelectAll"  AutoPostBack="true" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'ChkServiceGroup');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        
        
         <%--<Service Sub Group>--%>
        
         <tr height="150PX" >
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Service Sub Group</span>
                        </td>
                        <td valign="middle" width="65%" >
                        <table border="0" width="100%" cellspacing="0"   cellpadding="0">
                        <tr >
                            <td width="75%">
                                <div runat="server" id="Div3" style="overflow: auto; position: absolute; height: 110px;
                                border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                width: 515px; border-bottom: black 1px solid; background-color: #eeeeee;">
                               <asp:CheckBoxList ID="ChkServiceSubGroup" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                               RepeatColumns="3" DataValueField="servicesubgroupid" DataTextField="servicesubgroup" AutoPostBack="true">                           
                               </asp:CheckBoxList>
                               </div>
                               </td>
                           </tr>
                           </table>
                        </td>
                        <td valign="top"  width="10%" >
                            <asp:CheckBox ID="ChkServiceSubGroupSelectAll"   AutoPostBack="true" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'ChkServiceSubGroup');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        
          <%--<Service  Group>--%>
        
         <tr height="150PX" >
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Service</span>
                        </td>
                        <td valign="middle" width="65%" >
                        <table border="0" width="100%" cellspacing="0"   cellpadding="0">
                        <tr >
                            <td width="75%">
                                <div runat="server" id="Div4" style="overflow: auto; position: absolute; height: 110px;
                                border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                width: 515px; border-bottom: black 1px solid;">
                               <asp:CheckBoxList ID="ChkServices" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                               RepeatColumns="3" DataValueField="servicetypeid" DataTextField="servicetype" >                           
                               </asp:CheckBoxList>
                               </div>
                               </td>
                           </tr>
                           </table>
                        </td>
                        <td valign="top"  width="10%" >
                            <asp:CheckBox ID="ChkServicesSelectAll" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'ChkServices');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        
        <%--<New Changs End >--%>
        
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Report Type <font color="red"><b>*</b></font></span></td>
            <td style="height: 21px" valign="top"  bgcolor="#eeeeee" >
                <asp:RadioButtonList ID="RDType" CssClass="normalTextSmaller" runat="server">
                  <asp:ListItem Value="0" Selected="True" Text="Daily"></asp:ListItem>
                  <asp:ListItem Value="1" Text="Monthly"></asp:ListItem>                  
                 </asp:RadioButtonList>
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
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Report Type</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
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
