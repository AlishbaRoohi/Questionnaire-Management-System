<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="allquestionnaires.aspx.cs" Inherits="DB_Project___Web.allquestionnaires" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="jumbotron">
        <h1>All questrionnaires</h1>
        <p class="lead">All the quetionaires are presented here</p>

    </div>

    <div class="row">
        <div class="col-md-12">

            <asp:Repeater ID="Repeatquestionnairedetail" runat="server">
                <ItemTemplate>
                    <br />
                    <p>QUESTIONNAIRE # <%# Container.ItemIndex + 1  %> </p>

                    <p id="qs_title" runat="server">TITLE:   <%#DataBinder.Eval(Container,"DataItem.title")%></p>

                    <p id="qs_description" runat="server">DESCRIPTION:   <%#DataBinder.Eval(Container,"DataItem.description")%></p>
                    <br />

                    <a href="/TeacherQuestion?id=<%#DataBinder.Eval(Container,"DataItem.qid")%>">
                        <input type="button" class="btn btn-primary btn-large" value="View Details" />
                        <a href="/Results">
               
                         <input type="button" id ="result_button" class="btn btn-primary btn-large" value="Results" />
                 
                         </a>
                    </div>
                </ItemTemplate>
            </asp:Repeater>


        </div>

    </div>

</asp:Content>
