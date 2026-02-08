clc;clear;close all;

%% Input connection information
serverID = "opc.tcp://Andy:49580";
% ns=2;s=Process Data.temperature;
nodeIdx = 2;
nodeID = "Process Data.temperature";

%% Connect to server
client = opcua(serverID);
connect(client);
if ~client.isConnected
    error('Connection to OPC UA server failed.');
end
node = opcuanode(nodeIdx,nodeID,client);

%% Read values until stop flag is given
y_raw = []; 
stop = false;
prev_time = datetime("today",TimeZone="local");
while ~stop
    [val,time,~] = readValue(client, node);
    if val == 999 % use 999 as stop flag
        stop = true;
        break
    end
  
    if floor(time.Second) ~=floor(prev_time.Second)
        y_raw(end + 1) = val;
    end
    pause(0.3); % save cpu by sleeping between reads
end 
disconnect(client)

%% analyze signal
y_len = length(y_raw);
t = 0:y_len-1;
% Filter signal
y_filt = y_raw;
for i = 3:y_len
    y_filt(i) = 0.5*y_filt(i)+0.35*y_filt(i-1)+0.15*y_filt(i-2);
end
% calculate mean
y_mean = mean(y_raw);

%% plot results
figure;hold on; grid on;
plot(t,y_raw,"r")
plot(t,y_filt,"b")
yline(y_mean)
legend(["raw data","filtered data","mean"])
xlabel('Sample time [s]');
ylabel('Value [deg.C]');
ylim([10,35])
title('Raw and Filtered Signal Data');
