{{- define "nexusbridge.name" -}}
{{- .Chart.Name -}}
{{- end -}}

{{- define "nexusbridge.fullname" -}}
{{- printf "%s-%s" .Release.Name .Chart.Name | trunc 63 | trimSuffix "-" -}}
{{- end -}}
