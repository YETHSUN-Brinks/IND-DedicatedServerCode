<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="EmployeeTransferDetails.aspx.cs" Inherits="management_branch_bemp_EmployeeTransferDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        
        <tr runat="server" id="Tr1">
            <td valign="top" align="left" style="width: 5%">
                <span id="spanEmpname" runat="server"  class="normalTextSmallerBold">Employee Name</span>
            </td>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblname" class="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>     
        <tr runat="server" id="TrEmpCode">
            <td valign="top" align="left" style="width: 5%">
                <span class="normalTextSmallerBold">Employee Code</span>
            </td>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblempcode" class="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>         
        <tr id="trBranch" runat="server">
            <td valign="top" align="left" style="width: 5%">
                <span class="normalTextSmallerBold">Current Branch</span>
            </td>
             <td valign="top" align="left" width="25%">
                <asp:Label ID="lblcurrentbranch" class="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="tr2" runat="server">
            <td valign="top" align="left" style="width: 5%">
                <span class="normalTextSmallerBold">Transfer to Branch</span>
            </td>
            <td valign="top" id="td1" runat="server">
                <asp:DropDownList ID="ddltransferto" runat="server" AutoPostBack="true" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname">
                </asp:DropDownList>
            </td>
        </tr> 
        <tr id="tr3" runat="server">
            <td valign="top" align="left" style="width: 5%">
                <span class="normalTextSmallerBold">Remarks <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" id="td2" runat="server">
                <asp:TextBox ID ="Txtremarks" runat ="server" Width="173px"></asp:TextBox>
            </td>
        </tr> 

    </table>
    <table cellspacing="2" cellpadding="3" width="100%" border="0">
     <tr>
        <td width="25%">&nbsp;
         </td>
         <td valign="top" align="left">
                            <input id="lbsubmit" type="submit" value="Transfer Employee" name="lbsubmit" runat="server"
                                accesskey="s" onserverclick="lbsubmit_ServerClick">
          </td>
    </tr>   
    </table>
</asp:Content>

