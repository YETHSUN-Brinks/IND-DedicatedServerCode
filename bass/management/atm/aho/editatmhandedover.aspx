<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatmhandedover"
    CodeFile="editatmhandedover.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

<%--<%@ Register TagPrefix="BA" TagName="AtmInRS" Src="~/UserControls/AtmInRouteSheet.ascx" %>--%>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%--<%@ Register TagPrefix="BA" TagName="ATMInRS" Src="~/UserControls/ATMInRoute.ascx" %>--%>
<asp:Content ContentPlaceHolderID="CPH1" ID="Content2" runat="server">
     <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit HandOver </font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <script language="JavaScript">
        var DHTML = (document.getElementById || document.all || document.layers);
        function getObj(name) {
            if (document.getElementById) {
                this.obj = document.getElementById(name);
                this.style = document.getElementById(name).style;
            }
            else if (document.all) {
                this.obj = document.all[name];
                this.style = document.all[name].style;
            }
            else if (document.layers) {
                this.obj = document.layers[name];
                this.style = document.layers[name];
            }
        }
        var SwitchD = 294;
        function move(amount) {
            if (!DHTML) return;
            var x = new getObj('ctl00_CPH2_divatm');
            SwitchD += amount;
            x.style.top = SwitchD;
        }
        function ApplyRemarkAll(objRef) {

            //var GridView = objRef.parentNode.parentNode.parentNode;
            var GridView = document.getElementById("ctl00_CPH2_dgdetail");
            if (GridView != null) {
                    var inputList = GridView.getElementsByTagName("textarea");
                    var txtRemarks = document.getElementById("ctl00$CPH2$txtbRemarks");
                     if (txtRemarks.value.trim() == '') {
                            alert("Please Enter Remarks")
                            return false;
                      }
                      else 
                      {
                            for (var i = 0; i < inputList.length; i++) 
                                {
                                    var row = inputList[i].parentNode.parentNode;
                                    inputList[i].innerText = txtRemarks.innerText;
                                 }
                                 return false;
                       }
                    
                }            
            else
               {return false;}
            }


            function ValidateNConfirm(objRef) {
               
                var GridView = document.getElementById("ctl00_CPH2_dgdetail");               
                var row = (objRef.parentNode.parentNode);               
                var txtremarks = row.cells[12].getElementsByTagName("textarea")[0];
                
                if (txtremarks != null) {
                    if (txtremarks.value == "") {
                        alert("Please Enter Remarks")
                        return false;
                    }
                    else {
                        if (confirm("Do You want to delete this record?") == true)
                            return true;
                        else
                            return false;
                    }
                }
                else
                {return false;}        
        }
        //-->
    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" DataValueField="branchid"
                    DataTextField="branchname" CssClass="fr2">
                </asp:DropDownList>
                <a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../../images/new.gif" border="0" runat="server"
                        id="imgbranch"></a>
                <asp:RangeValidator ID="rangeddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Branch name" MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlbranch"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblbranch" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbank" runat="server" AutoPostBack="True" DataValueField="customerid"
                    DataTextField="customername" CssClass="fr2">
                </asp:DropDownList>
                <a href="javascript:GetUrl('../../branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                    <img alt="Add New Customer" src="../../../images/new.gif" border="0" id="imgcustomer"
                        runat="server"></a>
                <asp:RangeValidator ID="Rangeddlbank" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Customer " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlbank"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblcustname" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmnumber" runat="server" DataValueField="atmid" DataTextField="atmnumber"
                    CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangeddlatmnumber" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Atm" MaximumValue="9999999" MinimumValue="1"
                    ControlToValidate="ddlatmnumber"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblatm" Visible="true" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextBigBold" ID="lblatmno" Visible="false" runat="server"></asp:Label>
                &nbsp; <span class="normalTextSmallerBold"><font color="purple">View ATM info</font>
                </span>&nbsp; <a runat="server" id="acatm">
                    <img alt="View Atm Information" src="../../../images/icon_detail.gif" border="0"></a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Handed Over Date"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstatusdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label CssClass="normalTextBigBold" ID="lbltodate" Visible="false" runat="server"></asp:Label>
                <span class="normalTextSmallerBold"><font color="red">(dd/mm/yyyy)</font> </span>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter ATM handed Over Date" ControlToValidate="txtstatusdate"
                    CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rgtxtstatusdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper ATM Handed Over date Ex. 01/02/2006"
                    ControlToValidate="txtstatusdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Reason <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmreason" runat="server" DataValueField="reasonid" DataTextField="reason"
                    CssClass="fr2">
                </asp:DropDownList>
                <a href="javascript:GetUrl('../areason/editatmReason.aspx?flg=3&amp;su=')">
                    <img alt="Add New AtmReason" src="../../../images/new.gif" id="imgatm" runat="server"
                        border="0"></a>
                <asp:RangeValidator ID="rangeatmreason" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Atm Reason " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlatmreason"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblatmreason" Visible="true" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextBigBold" ID="lblreasonid" Visible="false" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"
                    Width="320" Rows="4"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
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
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="right" width="20%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server">
                        <td valign="top" align="left" width="30%">
                            <input type="submit" id="lbapex" accesskey="p" value="Approve &amp; Exit" runat="server">
                            <input accesskey="r" id="lbreject" onclick="GetUrl('../atmrej/rejectatm.aspx?flg=3&amp;statusid=4&amp;hidpath=../../atm/aho/atmhandedover.aspx&amp;su=')"
                                type="button" value="Reject" runat="server">
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel">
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2" style="height: 20px">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2" style="height: 20px">
                <table width="50%" id="tblApply"  >
                    <tr>
                        <td class="smlheading">
                            <asp:Label ID="lblRemarks" Text="Remarks :" runat="server" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtbRemarks" Width="250px" TextMode="MultiLine" CssClass="fr2" runat="server"
                                ValidationGroup="RemarksNReason" Visible="false"></asp:TextBox>
                          <%--  <asp:RequiredFieldValidator ID="ReqFldTxtRemark" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please Enter remarks." ControlToValidate="txtbRemarks"></asp:RequiredFieldValidator>--%>
                        </td>                        
                        <td>
                            <asp:Button ID="btnApply" Height="24px" Width="100px" CausesValidation="true" OnClientClick="return ApplyRemarkAll(this);"
                                runat="server" Text="Apply All" ValidationGroup="RemarksNReason" Visible="false" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <asp:DataGrid ID="dgdetail" DataKeyField="dailyrunatmid" runat="server" Width="100%"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="false">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" CssClass="grid-edit-column" VerticalAlign="Middle">
                            </ItemStyle>
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblIsDelete" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.isdeleteallowed")%>'
                                    Visible="False" />
                                <asp:Label ID="lblDAtmid" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'
                                    Visible="False" />
                                     <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.atmid")%>'
                                    Visible="False" />
                                     <asp:Label ID="lbldailyrunid" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunid")%>'
                                    Visible="False" />
                                <asp:ImageButton runat="server" AccessKey="c" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible="False" AlternateText="Cancel" CausesValidation="False" ID="cmddel" CommandName="Delete">
                                </asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="RunDate">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" CssClass="grid-first-item" VerticalAlign="Middle">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblrundate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Start Time">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblArr" CssClass="normalTextSmaller" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.arrivaltime"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                          <asp:TemplateColumn HeaderText="Run#">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.runno")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Service">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblServiceType" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.servicetype")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Status">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbllogouttime" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.statusname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Vahicle #">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblvehicle" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.vehicleno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="MVR">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblMVR" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.mvrstatus")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <%--<asp:TemplateColumn HeaderText="VMS">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblvmsentry" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.vmsentry")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>--%>
                        <asp:TemplateColumn HeaderText="CBR">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblcbrentry" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.cbrentry")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="VCB">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblvcbentry" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.vcbentry")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="FLM">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblflmentry" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.flmentry")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Lock Close">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbluserip" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.lockclose")%>'
                                    Visible="True" />
                                <%--  <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%#GetLock(DataBinder.Eval(Container, "DataItem.lockclose"))%>'
                                Visible="True" />--%>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Remarks">
                            <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:TextBox ID="lblRemark" Width="200" Font-Size="Small" CssClass="normalTextSmaller"
                                    runat="server" TextMode="MultiLine" Visible="False" />
                                <asp:Label ID="lblremarksmsg" runat="server" Text="" ForeColor="Red"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                <%--  <BA:AtmInRS id="AtmNotC" visible=false runat=server EnableViewState =false  />
                <BA:AtmInRS id="AtmC" visible=false runat=server  EnableViewState =false />
                <BA:AtmInRS id="AtmCBR" visible=false runat=server  EnableViewState =false />
                --%>
            </td>
        </tr>
    </table>
</asp:Content>
