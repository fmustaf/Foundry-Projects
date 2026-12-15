// Author: Faisal Mustafa
targetScope = 'resourceGroup'

@description('Azure region for the resources. Both models must be available with sufficient quota in this region.')
param location string = resourceGroup().location

@description('Globally unique name for the App Service web app.')
@minLength(2)
@maxLength(50)
param webAppName string = 'wealth-supervision-${uniqueString(resourceGroup().id)}'

@description('Name of the new App Service plan, used only when an existing plan ID is not supplied.')
param appServicePlanName string = '${webAppName}-plan'

@description('Optional resource ID of an existing Windows App Service plan in the selected region. Leave empty to create a plan.')
param existingAppServicePlanResourceId string = ''

@description('App Service plan SKU. The plan is billed while it exists.')
@allowed([
  'B1'
  'B2'
  'S1'
  'P1v3'
])
param appServicePlanSku string = 'B1'

@description('Name of the Application Insights resource.')
param applicationInsightsName string = '${webAppName}-insights'

@description('Globally unique lowercase name for the Foundry resource. Use only lowercase letters, numbers, and hyphens.')
@minLength(2)
@maxLength(64)
param foundryAccountName string = 'wealth-ai-${uniqueString(resourceGroup().id)}'

@description('Name of the Foundry project.')
param foundryProjectName string = 'wealth-supervision'

@description('Public Git repository containing the application. To deploy a fork, enter its public HTTPS Git URL.')
param sourceRepositoryUrl string = 'https://github.com/fmustaf/Foundry-Projects.git'

@description('Branch in the source repository to deploy. App Service performs a manual source integration; later pushes do not automatically redeploy.')
param sourceBranch string = 'main'

@description('Deployment type for both models. Check availability and quota in the selected region.')
@allowed([
  'GlobalStandard'
  'Standard'
])
param modelDeploymentSku string = 'GlobalStandard'

@description('Model version available in the selected region.')
param modelVersion string = '2025-04-14'

@description('Capacity for each model deployment. Capacity is subject to subscription quota and model availability.')
@minValue(1)
param modelCapacity int = 1

var workspaceName = '${webAppName}-logs'
var foundryUserRoleId = '53ca6127-db72-4b80-b1b0-d745d6d5456d'

resource logWorkspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: workspaceName
  location: location
  properties: {
	retentionInDays: 30
	sku: {
	  name: 'PerGB2018'
	}
  }
}

resource insights 'Microsoft.Insights/components@2020-02-02' = {
  name: applicationInsightsName
  location: location
  kind: 'web'
  properties: {
	Application_Type: 'web'
	WorkspaceResourceId: logWorkspace.id
  }
}

resource foundry 'Microsoft.CognitiveServices/accounts@2025-06-01' = {
  name: foundryAccountName
  location: location
  kind: 'AIServices'
  sku: {
	name: 'S0'
  }
  identity: {
	type: 'SystemAssigned'
  }
  properties: {
	allowProjectManagement: true
	customSubDomainName: foundryAccountName
	disableLocalAuth: true
	publicNetworkAccess: 'Enabled'
  }
}

resource project 'Microsoft.CognitiveServices/accounts/projects@2025-06-01' = {
  parent: foundry
  name: foundryProjectName
  location: location
  identity: {
	type: 'SystemAssigned'
  }
  properties: {
	displayName: foundryProjectName
	description: 'Wealth supervision demo project'
  }
}

resource reasoningModel 'Microsoft.CognitiveServices/accounts/deployments@2024-10-01' = {
  parent: foundry
  name: 'gpt-4.1'
  sku: {
	name: modelDeploymentSku
	capacity: modelCapacity
  }
  properties: {
	model: {
	  format: 'OpenAI'
	  name: 'gpt-4.1'
	  version: modelVersion
	}
  }
}

resource fastModel 'Microsoft.CognitiveServices/accounts/deployments@2024-10-01' = {
  parent: foundry
  name: 'gpt-4.1-mini'
  sku: {
	name: modelDeploymentSku
	capacity: modelCapacity
  }
  properties: {
	model: {
	  format: 'OpenAI'
	  name: 'gpt-4.1-mini'
	  version: modelVersion
	}
  }
}

resource appServicePlan 'Microsoft.Web/serverfarms@2024-11-01' = if (empty(existingAppServicePlanResourceId)) {
  name: appServicePlanName
  location: location
  sku: {
	name: appServicePlanSku
  }
  properties: {
	reserved: false
  }
}

resource webApp 'Microsoft.Web/sites@2024-11-01' = {
  name: webAppName
  location: location
  kind: 'app'
  identity: {
	type: 'SystemAssigned'
  }
  properties: {
	serverFarmId: empty(existingAppServicePlanResourceId) ? appServicePlan.id : existingAppServicePlanResourceId
	httpsOnly: true
	siteConfig: {
	  minTlsVersion: '1.2'
	  alwaysOn: true
	  netFrameworkVersion: 'v10.0'
	  appSettings: [
		{
		  name: 'PROJECT'
		  value: 'src/WealthSupervisionDemo/WealthSupervisionDemo.csproj'
		}
		{
		  name: 'Foundry__ProjectEndpoint'
		  value: 'https://${foundryAccountName}.services.ai.azure.com/api/projects/${foundryProjectName}'
		}
		{
		  name: 'Foundry__FastDeployment'
		  value: fastModel.name
		}
		{
		  name: 'Foundry__ReasoningDeployment'
		  value: reasoningModel.name
		}
		{
		  name: 'Foundry__UseMockMode'
		  value: 'true'
		}
		{
		  name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
		  value: insights.properties.ConnectionString
		}
		{
		  name: 'ApplicationInsightsAgent_EXTENSION_VERSION'
		  value: '~2'
		}
	  ]
	}
  }
  dependsOn: [
	project
  ]
}

resource foundryUserRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(foundry.id, webApp.id, foundryUserRoleId)
  scope: foundry
  properties: {
	roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', foundryUserRoleId)
	principalId: webApp.identity.principalId
	principalType: 'ServicePrincipal'
  }
}

resource sourceControl 'Microsoft.Web/sites/sourcecontrols@2024-11-01' = {
  parent: webApp
  name: 'web'
  properties: {
	repoUrl: sourceRepositoryUrl
	branch: sourceBranch
	isManualIntegration: true
	isMercurial: false
  }
}

output appUrl string = 'https://${webApp.properties.defaultHostName}'
output projectEndpoint string = 'https://${foundryAccountName}.services.ai.azure.com/api/projects/${foundryProjectName}'
output sourceRepository string = sourceRepositoryUrl
output sourceBranchDeployed string = sourceBranch
