<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="CashBurialReconStatement.aspx.cs" Inherits="BurialAccount_CashBurialReconStatement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Reports<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Burial Recon Statement&nbsp;</font></font> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">

    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
       
      
       <%-- <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../images/0x0.gif" border="0">
            </td>
        </tr>--%>
        <tr>
           
            <td width="80%" bgcolor="#ffffff" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0" height="500" class="tan-border">
                    <tr>
                        <td valign="top">
                            <div>
                                <table width="100%">
                                     <tr>
                                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="lbltitle" runat="server">Burial Recon Statement Report </asp:Label></td>
                                      </tr>
                                     <tr>
                                        <td width="25%">
                                            <span class="normalTextSmallerBold">Branch Name <font color="red"><b>*</b></font></span>
                                        </td>
                                        <td width="75%" bgcolor="#eeeeee">   
                                        <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td width="85%">
                                                     <div  style="height:200;overflow:auto;border:solid 1px Black;border-color:Black" >
                                                    <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                                        RepeatDirection="Horizontal"  DataValueField="branchid" 
                                                             DataTextField="branchname" AutoPostBack="true"
                                                        RepeatColumns="4" onselectedindexchanged="chkbranch_SelectedIndexChanged">
                                                    </asp:CheckBoxList></div> </td>
                                                <td align="right" valign="top">
                                                    <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true" ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                                        Text="Select All" /></td>
                                            </tr>
                                        </table>
                                         </td>
                                    </tr>
                                    <tr>
                                        <td width="25%">
                                            <span class="normalTextSmallerBold">Billing Customer Id<font color="red"><b>*</b></font></span>
                                        </td>
                                        <td width="75%">
                                            <asp:DropDownList ID="ddlbilltoCustomer" Width="175" runat="server" DataTextField="billtocustomer"
                                                DataValueField="billtocustomerid" AutoPostBack ="true"  
                                                onselectedindexchanged="ddlbilltoCustomer_SelectedIndexChanged">                                                
                                              
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                   <tr>
                                        <td width="25%">
                                            <span class="normalTextSmallerBold">Customer Name<font color="red"><b>*</b></font></span>
                                        </td>
                                        <td width="75%" bgcolor="#eeeeee">
                                             
                                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                                <tr>
                                                    <td width="85%">
                                                         <div  style="height:200;overflow:auto;border:solid 1px Black;border-color:Black" >
                                                        <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkCustomer"
                                                            RepeatDirection="Horizontal"  DataValueField="customerid" DataTextField="customername" AutoPostBack="true"
                                                            RepeatColumns="4">
                                                        </asp:CheckBoxList></div> </td>
                                                    <td align="right" valign="top">
                                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true" ID="chkAllCustomer" onClick="javascript:SelectAll(this.checked,this.id,'chkCustomer');"
                                                            Text="Select All" /></td>
                                                </tr>
                                            </table>
                                         </td>
                                    </tr>
                                   
                                   
                                    <tr>
                                        <td width="25%">
                                            <span class="normalTextSmallerBold"> Date<font color="red"><b>*</b></font></span>
                                        </td>
                                        <td width="75%" bgcolor="#eeeeee">
                                            <asp:TextBox runat="server" ID="txtdate"></asp:TextBox><asp:Label ID="Label1" style="font-size:xx-small " runat="server" Text="(Ex. DD/MM/YYYY)"></asp:Label>

                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                                                Display="Dynamic" ErrorMessage="Please enter Date" ControlToValidate="txtdate"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. DD/MM/YYYY" ControlToValidate="txtdate"
                                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%">
                                        </td>
                                        <td colspan="2" align="left">
                                            <asp:Button ID="btnsubmit" AccessKey ="S" Text="Submit" name ="btnsubmit" 
                                                runat="server" onclick="btnsubmit_Click" />                                            
                                        </td>
                                    </tr>                                   
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr height="1">
                        <td align="center" valign="top" width="100%" colspan="2">
                            <!--#Include virtual="../includes/footer.inc"-->
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    
    </table>
</asp:Content>

