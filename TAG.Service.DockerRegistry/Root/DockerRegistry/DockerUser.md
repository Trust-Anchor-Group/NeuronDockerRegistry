Title: Users
Copyright: /Copyright.md
Master: /Master.md
JavaScript: /Events.js
JavaScript: Docker.js
JavaScript: /TargetBlank.js
Script: /Controls/SimpleTable.script
UserVariable: User
Privilege: DockerRegistry
Login: /Login.md
CSS: Style.cssx
Parameter: Guid

{{
DockerUser := select top 1 * from TAG.Networking.DockerRegistry.Model.DockerUser where Guid=Guid;

if DockerUser = null then
	NotFound("User with Guid " + Guid + " does not exist.");
DockerDashboardAssertPermisions(DockerUser, "DockerRegistry.Read");

Storage := DockerUser.GetStorageNonBlocking();
DockerDashboardAssertPermisions(Storage, "DockerRegistry.Read");

if exists(Posted) then
(
	if Posted matches { "delete": Bool(PDelete) } and PDelete = true then (
		DockerDashboardAssertPermisions(DockerUser, "DockerRegistry.Delete");
		DeleteObject(DockerUser);
		TemporaryRedirect("DockerUsers.md");
	);

	if Posted matches { "maxStorage": Number(PMaxStorage) } and PMaxStorage > 0 then (
		DockerDashboardAssertPermisions(Storage, "DockerRegistry.Update");
		Storage.MaxStorage:= PMaxStorage;
		UpdateObject(Storage);
	);

	if Posted matches { "brokerAccount": String(PBrokerAccount) } then (
		DockerUser.AccountName:=PBrokerAccount;
		DockerDashboardAssertPermisions(DockerUser, "DockerRegistry.Update");
		UpdateObject(DockerUser);
	);

	if Posted matches { "createRepository": Bool(PCreate), "repositoryName": PRepositoryName, "visibility": PVisibility} then
	(
		if not StartsWith(PRepositoryName, DockerUser.AccountName + "/") then
			Authorize(User, "Administrator.Docker.Create");

		DockerCreateRepository(PRepositoryName, DockerUser.Guid.ToString(), PVisibility = "private");
		DockerDashboardAssertPermisions(DockerUser, "DockerRegistry.Create");
		]]+> created repository at ((MarkdownEncode(Str(PRepositoryName) ) )) [[
	)
);
"";
}}

================================================================================================================================
	
# Docker User: {{MarkdownEncode(DockerUser.AccountName)}}

============================================================================

<div class="docker-double">
	<form method="POST" onsubmit="DockerAreYouSure(event, 'Are you sure you want to update the storage limit?')">
		<h2>Update Storage</h2>
		<input name="maxStorage" value="{{Storage.MaxStorage}}">
		<button>Update</button>
	</form>
	<form method="POST" onsubmit="DockerAreYouSure(event, 'Are you sure you want to update the owner account?')">
		<h2>Broker Account</h2>
		<input name="brokerAccount" value="{{HtmlAttributeEncode(DockerUser.AccountName)}}">
		<button>Update</button>
	</form>
<div>

============================================================================

<h2>
StorageUsed: {{
	Used := ToMetricBytes(Storage.UsedStorage);
    Max := ToMetricBytes(Storage.MaxStorage);
	]] ((Used)) / ((Max)) [[;
}}
</h2>



## Owned repositories

<div class="docker-double">
<form action="" method="POST">
	<input name="createRepository" value=true hidden>
	<p>
		<label for="repositoryName">Repository Name</label>  
		<input type="text" id="RepositoryName" name="repositoryName" autofocus required/>
	</p>
	<p>
		<label for="visibility">Visibility</label>  
		<select name="visibility" id="visibility" required>
		<option value="public" selected>Public</option>
		<option value="private">Private</option>
		</select>
	</p>

	<button>Create repository</button>
</form>

{{
PrepareTable(()->
(
	Page.Order:="Repositories";
	select * from DockerRepository where OwnerGuid = DockerUser.Guid
));

}}

| {{Header("Repository","RepositoryName")}} | 
|:----------|
{{foreach Repository in Page.Table do
(
	]]| [((MarkdownEncode(Repository.RepositoryName) ))](DockerRepository.md?Guid=((Repository.Guid))) [[;
	]]|
[[
)
}}

</div>


============================================================================

<div class="docker-row">
	<form method="POST" onsubmit="DockerAreYouSure(event, 'Are you sure you want to delete this user and all its repositories?')">
		<input name="delete" value="true" hidden>
		<button class="negButton">Delete Docker User</button>
	</form>
	<button onclick="OpenPage('DockerStorage.md?Guid={{Storage.Guid}}')">Storage</button>
	<div>
		<p><small>Actor GUID: {{DockerUser.Guid}}</small></p>
		<p><small>Storage GUID: {{Storage.Guid}}</small></p>
	</div>
</div>
