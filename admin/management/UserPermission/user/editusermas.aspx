<%@ Page Language="vb" AutoEventWireup="false" Inherits="admin.editusermas" MasterPageFile="~/MPadminMain.master"
    CodeFile="editusermas.aspx.vb" %>

<%--<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>--%>
   <%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.jQuery.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.WebUI.WebDataInput.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>


<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Management&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;User </font></font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <style>
        .igdd_ListItem
        {
            padding-right: 0px;
            padding-left: 0px;
        }
    </style>

    <script language="javascript">
        function Validate() {
            var ChkIsMobileUser = document.getElementById("ctl00_CPH2_ChkIsMobileUser");
            //alert(ChkIsMobileUser.checked);
            var ckmob = ChkIsMobileUser.checked

            var ChkIsApplicationUser = document.getElementById("ctl00_CPH2_ChkIsApplicationUser");
            //alert(ChkIsApplicationUser.checked);  
            var ckusr = ChkIsApplicationUser.checked

            if (ckmob == false && ckusr == false) {
                alert("Please Select atleast 1 User Acesess");
                return false;
            }
            else {
                return true;
            }

        }
    </script>
     <asp:ScriptManager runat="server" ID="sm1">
        </asp:ScriptManager>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2" style="height: 10px">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Agency<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlAgency" AutoPostBack="True" runat="server" CssClass="fr2"
                    DataTextField="agencyname" DataValueField="agencyid">
                </asp:DropDownList>
                &nbsp;&nbsp;<asp:RangeValidator ID="rvagency" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlAgency" ErrorMessage="Please Select Agency"
                    Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Branch<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" AutoPostBack="True" runat="server" CssClass="fr2"
                    DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
                &nbsp;&nbsp;<asp:RangeValidator ID="rvbranch" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch"
                    Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Employee Name<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
            <table>
            <tr>
            <td>
              <ig:WebDropDown ID="ddlemp" runat="server" Width="200px" ValueField="employeeid" TextField="fname">
    </ig:WebDropDown></td>
                <td>
                &nbsp;&nbsp; <a href="javascript:GetUrl('../../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Employee" src="../../../images/new.gif" border="0"></a>
               <%-- <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlemp" ErrorMessage="Please Select Employee"
                    Type="Integer"></asp:RangeValidator>--%>
                    </td>
                    </tr>
                    </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Group<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
             
                <asp:DropDownList ID="ddlgroup" runat="server" CssClass="fr2" DataTextField="groupname"
                    DataValueField="groupid">
                </asp:DropDownList>
                &nbsp;&nbsp; <a href="javascript:GetUrl('../../../management/UserPermission/group/editGroup.aspx?flg=3&amp;su=')">
                    <img alt="Add New Group" src="../../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="rvgroup" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlgroup" ErrorMessage="Please Select Group"
                    Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 21px">
                <span class="normalTextSmallerBold">Login Name<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" style="height: 21px">
            <table>
          <tr>
                
                <td><asp:TextBox ID="txtuser" runat="server" CssClass="fr2"></asp:TextBox> &nbsp;&nbsp;<asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator1" runat="server" EnableClientScript="True" Display="Dynamic"
                    CssClass="normalTextSmallerBold" ErrorMessage="Please enter the user name" ControlToValidate="txtuser"></asp:RequiredFieldValidator> </td>
               <td> <asp:Button ID="ibtnsearch" runat="server" Width="95px" 
                    OnClick="ibtnsearch_Click" Text="Check in GAD" Height="20px" /> &nbsp;&nbsp; </td>
           
                    <td>
                                <ig:WebDropDown ID="dduserinfo" runat="server" EnableTheming="true" Width="400px"
                                    DropDownContainerHeight="240px" EnableDropDownAsChild="false" EnableAnimations="false" DropDownAnimationDuration="1000" AutoSelectOnMatch="false"
                                    DropDownContainerWidth="520px"  KeyField="username" ValueField="username" TextField="empname"  OnSelectionChanged="dduserinfo_SelectionChanged" AutoPostBackFlags-SelectionChanged ="On">
                                    <HeaderTemplate>
                                        <table style="height: 20px; background-color: Silver; width:100%;
                                            color: White; font-size: 15px; font-weight: bold;" >
                                            <tr>
                                                <td style="width: 155px;">
                                                    <asp:Label runat="server" id="lblempname" Font-Size="Smaller" Text="Emp Name"></asp:Label>
                                                </td>
                                                <td style="width: 100px;">
                                                 <asp:Label runat="server" id="lblusername" Font-Size="Smaller" Text="UserName"></asp:Label>
                                                </td>
                                                <td style="width: 265px;">
                                                  <asp:Label runat="server" id="lblemail" Font-Size="Smaller" Text="Email Id"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table style="width: 100%;background-color:White;font-size:10px">
                                            <tr style="border-bottom: solid 1px #ff0000; ">
                                                <td style="width: 155px; ">
                                                    <%# DataBinder.Eval(Container.DataItem, "empname")%>
                                                </td>
                                                <td style="width: 100px; ">
                                                    <%# DataBinder.Eval(Container.DataItem, "username")%>
                                                </td>
                                                <td style="width: 265px;">
                                                    <%# DataBinder.Eval(Container.DataItem, "email")%>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </ig:WebDropDown>
                
                
                    </td>
                    </tr>
                      </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">
                    <asp:Label ID="lblpwd" Text="Password" runat="server"></asp:Label><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtpwd" runat="server" CssClass="fr2" Visible="True" TextMode="Password"
                    MaxLength="8"></asp:TextBox>
                <asp:Label ID="LblPsw" runat="server" Visible="false" CssClass="normalTextSmallerBold"
                    Text="N\A"></asp:Label>
                <asp:RequiredFieldValidator ID="rfvpwd" runat="server" EnableClientScript="True"
                    Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter the password"
                    ControlToValidate="txtpwd"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="regularexppass" runat="server" EnableClientScript="True"
                    CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtpwd"
                    ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">
                    <asp:Label ID="Label1" Text="Application Access" runat="server"></asp:Label><font
                        color="red"><b>*</b></font> </span>
            </td>
            <td valign="top" style="height: 23px">
                <asp:CheckBox ID="ChkIsMobileUser" CssClass="normalTextSmallerBold" Text="Is Mobile User"
                    runat="server" Checked="false"  AutoPostBack="true"/>
                <asp:CheckBox ID="ChkIsApplicationUser" CssClass="normalTextSmallerBold" Text="Is Application User"
                    runat="server" Checked="true" AutoPostBack="true"/>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Password Policy</span>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:BulletedList ID="blist" ForeColor="red" runat="server" CssClass="normalTextSmallerBold">
                    <asp:ListItem Text="Password must contain atleast one upper case and one lower case character (e.g. a-z, A-Z)"></asp:ListItem>
                    <asp:ListItem Text="Password must contain atleast one digit (e.g. 0-9) "></asp:ListItem>
                    <asp:ListItem Text="Password must contain atleast one special character e.g. ( !@# )"></asp:ListItem>
                    <asp:ListItem Text="Password must have minimum 6 characters, not more than 8 characters"></asp:ListItem>
                </asp:BulletedList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" Visible="False" CssClass="normalTextSmaller" runat="server"
                        Text="Please select Vendor Name"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" Visible="False" CssClass="normalTextSmaller" runat="server"
                        Text="Please select Product Name"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="22%">
                            &nbsp;
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" runat="server" accesskey="c" type="button" value="Cancel">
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
            <td valign="top" colspan="2" height="215">
                <%--<span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>--%>
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Add : <b>ALT+S </b>
                </span>&nbsp; <span class="normalTextSmaller"><font color="red"><b></b></font>Cancel
                    : <b>ALT+C </b></span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
    </table>
</asp:Content>
