<?xml version='1.0' encoding='UTF-8'?>
<Project Type="Project" LVVersion="25008000">
	<Property Name="NI.LV.All.SaveVersion" Type="Str">25.0</Property>
	<Property Name="NI.LV.All.SourceOnly" Type="Bool">true</Property>
	<Item Name="My Computer" Type="My Computer">
		<Property Name="server.app.propertiesEnabled" Type="Bool">true</Property>
		<Property Name="server.control.propertiesEnabled" Type="Bool">true</Property>
		<Property Name="server.tcp.enabled" Type="Bool">false</Property>
		<Property Name="server.tcp.port" Type="Int">0</Property>
		<Property Name="server.tcp.serviceName" Type="Str">My Computer/VI Server</Property>
		<Property Name="server.tcp.serviceName.default" Type="Str">My Computer/VI Server</Property>
		<Property Name="server.vi.callsEnabled" Type="Bool">true</Property>
		<Property Name="server.vi.propertiesEnabled" Type="Bool">true</Property>
		<Property Name="specify.custom.address" Type="Bool">false</Property>
		<Item Name="allow_every_tenth.vi" Type="VI" URL="../allow_every_tenth.vi"/>
		<Item Name="build_x.vi" Type="VI" URL="../build_x.vi"/>
		<Item Name="build_y.vi" Type="VI" URL="../build_y.vi"/>
		<Item Name="clear_logfile.vi" Type="VI" URL="../clear_logfile.vi"/>
		<Item Name="Custom_button.ctl" Type="VI" URL="../Custom_button.ctl"/>
		<Item Name="initialize_opc.vi" Type="VI" URL="../initialize_opc.vi"/>
		<Item Name="main.vi" Type="VI" URL="../main.vi"/>
		<Item Name="OPCUA_server_connect.vi" Type="VI" URL="../OPCUA_server_connect.vi"/>
		<Item Name="Server_sensor.vi" Type="VI" URL="../Server_sensor.vi"/>
		<Item Name="Shift_value.vi" Type="VI" URL="../Shift_value.vi"/>
		<Item Name="Temperature_sensor.vi" Type="VI" URL="../Temperature_sensor.vi"/>
		<Item Name="Write_to_file.vi" Type="VI" URL="../Write_to_file.vi"/>
		<Item Name="Write_to_server.vi" Type="VI" URL="../Write_to_server.vi"/>
		<Item Name="Dependencies" Type="Dependencies"/>
		<Item Name="Build Specifications" Type="Build"/>
	</Item>
</Project>
