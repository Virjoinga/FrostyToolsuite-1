using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "IntHubEntityData")]
	public class IntHubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "IntHub";
		public override dynamic Realm => Data.Realm;

		public IntHubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

