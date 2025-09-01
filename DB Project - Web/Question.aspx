<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Question.aspx.cs" Inherits="DB_Project___Web.Question" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="jumbotron">
       
        
        <h1 runat="server" id="title">Mathematical Perspectives</h1>
        <p class="lead" runat="server" id="description">A Survey of Skills, Strategies, and Attitudes</p>

    </div>

    <div class="row">
        <div class="col-md-12">
            <%--Repeater Start--%>

            <asp:Repeater ID="StudentQuestion" runat="server">

                <ItemTemplate>
                    <h4>  <%#DataBinder.Eval(Container,"DataItem.qs")%> </h4>
                    <div>
                        A - <asp:RadioButton ID="RadioButtonA"  GroupName="1" mcqid='<%#DataBinder.Eval(Container,"DataItem.mcq_id")%>' answer="a" Text='<%#DataBinder.Eval(Container,"DataItem.option_a")%>'  OnCheckedChanged="mcqValueChange"  runat="server"  AutoPostBack="true" /> 
                        <br />
                        B - <asp:RadioButton ID="RadioButtonB"  GroupName="1" mcqid='<%#DataBinder.Eval(Container,"DataItem.mcq_id")%>' answer="b" Text='<%#DataBinder.Eval(Container,"DataItem.option_b")%>' OnCheckedChanged="mcqValueChange" runat="server"  AutoPostBack="true" /> 
                        <br />
                        C - <asp:RadioButton ID="RadioButtonC"  GroupName="1" mcqid='<%#DataBinder.Eval(Container,"DataItem.mcq_id")%>' answer="c" Text='<%#DataBinder.Eval(Container,"DataItem.option_c")%>'  OnCheckedChanged="mcqValueChange" runat="server"  AutoPostBack="true" />
                        <br />
                       </div>


                </ItemTemplate>
            </asp:Repeater>




            <%--Repeater Start--%>
        </div>
    </div>

</asp:Content>
