<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="Day1_project.register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Registration</title>
    <style>
    .u{
        text-align :center,
    }
</style>
   
</head>


<body>

    <form id="form1" runat="server">

        <div class="header">
            <h1>
                <u>Student Registration</u>
            </h1>
        </div>

        <div class="reg">

            <asp:Label ID="lblID" runat="server" Text="Student ID"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox0" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="firstName" runat="server" Text="First Name"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lastname" runat="server" Text="Last Name"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="Email" runat="server" Text="Email"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="Phone" runat="server" Text="Phone"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="Age" runat="server" Text="Age"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="state" runat="server" Text="State"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="country" runat="server" Text="Country"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="address" runat="server" Text="Address"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox8" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="pin" runat="server" Text="Pin-code"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox9" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="clg" runat="server" Text="College Name"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox10" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="branch" runat="server" Text="Branch"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox11" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="sem" runat="server" Text="Semester"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox12" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblcity" runat="server" Text="city"></asp:Label>

            <asp:DropDownList 
                ID="ddlCity"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>


            <div class="buttons">

                <asp:Button ID="Sumbit" runat="server"
                    Text="Submit"
                    OnClick="Sumbit_Click" />

                <asp:Button ID="btnRead" runat="server"
                    Text="Read"
                    OnClick="btnRead_Click" />

                <asp:Button ID="btnUpdate" runat="server"
                    Text="Update"
                    OnClick="btnUpdate_Click" />

                <asp:Button ID="Delete" runat="server"
                    Text="Delete"
                    OnClick="Delete_Click" />

                <asp:Button ID="sub_btn" runat="server"
                    Text="Refresh"
                    OnClick="sub_btn_Click" />

  

            </div>

        </div>


    </form>

                    <h2>Student Records</h2>

<table border="1" cellpadding="10" cellspacing="0" width="100%">
    <thead>
        <tr style="background-color: #007bff; color: white;">
            <th>Student ID</th>
            <th>Name</th>
            <th>Email</th>
            <th>Phone</th>
            <th>City</th>
        </tr>
    </thead>

    <tbody>
        <asp:Repeater ID="rptStudents" runat="server">
            <ItemTemplate>
                <tr>
                    <td><%# Eval("ID") %></td>
                    <td><%# Eval("Fname") %></td>
                    <td><%# Eval("Email") %></td>
                    <td><%# Eval("Phone") %></td>
                    <td><%# Eval("CityName") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>

</body>
</html>