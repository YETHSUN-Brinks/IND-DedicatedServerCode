<%@ Page Language="VB" AutoEventWireup="false" CodeFile="StopDisplayImages.aspx.vb" Inherits="STOPS_StopDisplayImages" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

    <div id="divlst" style="height: 700px; overflow: scroll" runat="server">

                                                <asp:DataList ID="dlImages" runat="server" RepeatColumns="2" CellPadding="0" 

                                                    Width="95%">

                                                    <ItemTemplate>

                                                        <asp:Label ID="lblremarks" Text='<%# DataBinder.Eval(Container.DataItem, "remarks")%>'

                                                            runat="server" />

                                                        <%--<a id="imageLink" href='<%# String.Format("{0}", Eval("photolocalurl")) %>'

                                                            title='<%#String.Format("{0}<br/>Captured On: {1:dd/MM/yyyy HH:mm:ss} <br/>Synced On: {2:dd/MM/yyyy HH:mm:ss}", Eval("remarks"), Eval("capturedon"),Eval("SyncDate")) %>'

                                                            rel="lightbox[Brussels]" runat="server">--%>

                                                            <asp:Image ImageAlign="Left" ID="Image1" ImageUrl='<%# String.Format("{0}", Eval("photolocalurl")) %>'

                                                                runat="server" Width="400px" Height="600px" />

                                                        </a>

                                                    </ItemTemplate>

                                                    <ItemStyle BorderColor="LightBlue" BorderStyle="solid" BorderWidth="3px" HorizontalAlign="Center"

                                                        VerticalAlign="Bottom" />

                                                </asp:DataList>

                                              

                                            </div>
    </form>
</body>
</html>
