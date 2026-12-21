using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SelectEnumerationEntityData")]
	public class SelectEnumerationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectEnumeration";
		public override dynamic Realm => Data.Realm;

		public SelectEnumerationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

