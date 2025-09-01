<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TeacherQuestion.aspx.cs" Inherits="DB_Project___Web.TeacherQuestion" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="jumbotron">
        <h1>
            <asp:TextBox type="text" placeholder="Enter Title" runat="server" ID="title" CssClass="form-control">
            
            </asp:TextBox>


        </h1>
        <p class="lead">
            <asp:TextBox type="text" placeholder="Enter description" runat="server" ID="description" CssClass="form-control">
            
            </asp:TextBox>
        </p>

    </div>

    <asp:Button class="btn btn-primary btn-large" ID="CreateBtn" runat="server" Text="Create" OnClick="btnLogin_Click" />


    <div class="row">
        <div class="col-md-12">

            <p>
                <asp:TextBox type="text" placeholder="Enter question here" runat="server" ID="qss" CssClass="form-control"></asp:TextBox>


            </p>

            <div>
                A<asp:TextBox type="text" placeholder="Enter option a" runat="server" ID="option_a" CssClass="form-control"></asp:TextBox>
                <br />
                B<asp:TextBox type="text" placeholder="Enter option b" runat="server" ID="option_b" CssClass="form-control"></asp:TextBox>
                <br />
                C<asp:TextBox type="text" placeholder="Enter option c" runat="server" ID="option_c" CssClass="form-control"></asp:TextBox>
                <br />
                ans<asp:TextBox type="text" placeholder="Enter answer" runat="server" ID="ans" CssClass="form-control"></asp:TextBox>
                <asp:Button class="btn btn-primary btn-large" ID="Button1" runat="server" Text="Create" OnClick="btnmcqs_Click" />
            </div>


            <br />
            <br />






            <asp:Repeater ID="RepeatInformation" runat="server">
             
                <ItemTemplate>
                    <p id="qs_title" runat="server">QS :   <%#DataBinder.Eval(Container,"DataItem.qs")%> </p>
                    <div>
                        <p id="P1" runat="server">A -   <%#DataBinder.Eval(Container,"DataItem.option_a")%> </p>
                        <p id="P2" runat="server">B -   <%#DataBinder.Eval(Container,"DataItem.option_b")%> </p>
                        <p id="P3" runat="server">C -   <%#DataBinder.Eval(Container,"DataItem.option_c")%> </p>
                        <p id="P4" runat="server">Correct Option -   <%#DataBinder.Eval(Container,"DataItem.ans")%> </p>
                        <br />

                    </div>
                </ItemTemplate>
            </asp:Repeater>




        </div>

    </div>


</asp:Content>
