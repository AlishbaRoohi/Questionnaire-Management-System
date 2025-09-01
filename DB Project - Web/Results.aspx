<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Results.aspx.cs" Inherits="DB_Project___Web.Results" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="jumbotron">


        <h1 runat="server" id="title">Mathematical Perspectives</h1>
        <p class="lead" runat="server" id="description">A Survey of Skills, Strategies, and Attitudes</p>

    </div>

    <div class="row">
        <div class="col-md-12">
            <%--Repeater Start--%>
            <table class="table table-striped table-bordered" style="width: 100%">
                <tr>
                    <th>st_id	
                    </th>
                    <th>name	
                    </th>
                    <th>roll#	
                    </th>
                    <th>obtainMArks
                    </th>
                    <th>
                        <%--botton of view--%> 
                    </th>
                </tr>

                <asp:Repeater ID="ResultsRepeater" runat="server">

                    <ItemTemplate>
                        <tr>
                            <td> <%#DataBinder.Eval(Container,"DataItem.st_id")%>
                            </td>
                            <td>  <%#DataBinder.Eval(Container,"DataItem.name")%>
                            </td>
                            <td> <%#DataBinder.Eval(Container,"DataItem.roll_number")%>
                            </td>
                            <td> <%#DataBinder.Eval(Container,"DataItem.obtain_marks")%>
                            </td>
                            <td>
                                <%--botton of view--%> 
                            </td>
                        </tr>

                    </ItemTemplate>
                </asp:Repeater>

            </table>


            <%--Repeater Start--%>
        </div>
    </div>

</asp:Content>
