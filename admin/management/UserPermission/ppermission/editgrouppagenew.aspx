<%@ Reference Control="~/usercontrols/accesstype.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.editgrouppagenew"
    MasterPageFile="~/MPAdminMain.master" CodeFile="editgrouppagenew.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Management&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;User &nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                        border="0"><font face="arial" size="1">&nbsp; Page Group </font></font></font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

    <script language="javascript">
			function getListSelectedValues()
			{
				//var Source = document.getElementById("ddlGroup")
				//var Target = document.getElementById("hdnGroup")
				//var val = Source.value
				//Target.value = val;
				
				/*if (val != null && val != '' && val!='null')
					{return true;}
				else {return false;	}*/
			}
			
			function AccessidSum(objName)
			{//alert(objName)
			//var str = eval("document.all."+ objName +"_0");
			//alert(objName);
			//alert(document.getElementById(objName +"_0").value)
			//alert(str.value)
			}
    </script>

    <table class="tan-border" cellspacing="2" cellpadding="2" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td width="20%"><span class="normalTextSmallerBold">Interface Name<font color="red"><b>*</b></font></span></td>
                        <td width="40%"><span class="normalTextSmallerBold">Group Name<font color="red"><b>*</b></font></span></td>
                        <td width="25%"><span class="normalTextSmallerBold">Page Name</span></td>
                        <td width="15%"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                 <table cellspacing="1" cellpadding="1" width="100%" border="0">
                     <tr>
                        <td width="20%"><asp:DropDownList ID="ddlinterface1" runat="server" DataTextField="interfacename"  AutoPostBack="true" DataValueField="interfaceid" CssClass="fr2"></asp:DropDownList></td>
                        <td width="40%"><asp:DropDownList ID="ddlGroup" runat="server" DataValueField="GroupId" DataTextField="GroupName" AutoPostBack="true"></asp:DropDownList></td>
                        <td width="25%"><asp:DropDownList ID="ddlpage" Runat=server DataTextField="PageDesc" DataValueField="PageId" CssClass="fr2"></asp:DropDownList></td> 
                        <td width="15%"><asp:Label ID="hdnlblGroupId" Visible="False" runat="server"></asp:Label>
                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="ddlpage"
                            Display="None" ErrorMessage="Please Selec PageName" MaximumValue="999999" MinimumValue="1"
                            Type="Integer" CssClass="normalTextSmallerBold" Visible="False"></asp:RangeValidator>
                            
                             <asp:RequiredFieldValidator ID="RangeValidator2" runat="server" ControlToValidate="ddlGroup"
                              Display="None" ErrorMessage="Please Selec GroupName"  
                              CssClass="normalTextSmallerBold"></asp:RequiredFieldValidator>
                        </td>
                      </tr>
                  </table>   
         </td>  
            <td>
                <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                    AlternateText="Search"></asp:ImageButton></td>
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
                <asp:Label ID="lblmsg" ForeColor="#ff3333" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                    <asp:CheckBoxList runat=server ID="chkAccess" CssClass="normalTextSmaller" EnableViewState=true  Visible="false" DataTextField="accessname" DataValueField="accessid" RepeatDirection="Horizontal" RepeatColumns="6"></asp:CheckBoxList>
               </td>
        </tr>
        <tr>
            <td valign="top" bgcolor="#ffffff" colspan="2">
                <asp:DataGrid ID="dgPage" runat="server" Width="100%" AllowPaging="True" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2"
                    BorderStyle="None" DataKeyField="pageid" AutoGenerateColumns="False" ShowFooter="true"
                    EnableViewState="True" HeaderStyle-BackColor="#eeeeee">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbPageId" runat="server" CommandArgument="ibPageId" Text='Page Id'
                                    CommandName="pageid" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibPageId" runat="server" Visible="False" CommandArgument="ibPageId"
                                    AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"
                                    CommandName="pageid" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblpageid" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pageid")%>' runat="server" />
                                <asp:Label ID="lblinterfaceid"  Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.interfaceid")%>' runat="server" />
                                <asp:Label ID="lblaccessid"  Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.accessid")%>' runat="server" />
                                <asp:Label ID="lblpageaccessid"  Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pageaccessid")%>' runat="server" />
                                <asp:Label ID="lblgrouppageid"  Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.grouppageid")%>' runat="server" />
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="20%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbPage" runat="server" CommandArgument="ibpage" Text='Page Description'
                                    CommandName="pagedesc" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibpage" runat="server" Visible="False" CommandArgument="ibpage"
                                    AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"
                                    CommandName="Description" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblname" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pagedesc")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>   
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="center" Width="70%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle Width="70%" HorizontalAlign="left"  CssClass="grid-first-item" ></ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="lblaccess" runat="server" Text="Access" ForeColor="black"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <BA:AccessType ID="ucAccessType" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <TR>
			<TD vAlign="top" width="100%" colSpan="2"><BA:PAGEPOSITION id="PagePosition" runat="server" visible="True"></BA:PAGEPOSITION></TD>
		</TR>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="40%">
                            &nbsp;</td>
                        <td valign="top" align="left" width="60%">
                            <input runat="server" type="submit" value="submit" id="btnsubmit">&nbsp;
                            <input onclick="cancelme('GroupPageNew.aspx')" type="button" value="Cancel" id="Button1">
                        </td>
                        <td>
                            &nbsp;</td>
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>
            </td>
            
        </tr>
        
        <tr>
            <td colspan="2" valign="top" align="right">
                <asp:HyperLink id="HyperLink1"  Text="Click To Finalize A Group Permission" runat="server" NavigateUrl="finalizemenu.aspx" ForeColor="Blue"></asp:HyperLink>
            </td>
        </tr>
    </table>
</asp:Content>
