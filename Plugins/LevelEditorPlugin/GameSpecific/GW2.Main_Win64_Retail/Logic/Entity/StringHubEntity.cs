using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StringHubEntityData")]
	public class StringHubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StringHub";
		public override dynamic Realm => Data.Realm;

		public StringHubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

