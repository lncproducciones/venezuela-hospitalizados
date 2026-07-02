clear
dotnet clean
dotnet restore
dotnet publish -c Release -o ~/RLS/Sites/MICASAEAP/VzlaHospitalizados.Web
nemo ~/RLS/Sites/MICASAEAP/VzlaHospitalizados.Web
