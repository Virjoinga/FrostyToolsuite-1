using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SelectAntEnumerationEntityData")]
	public class SelectAntEnumerationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectAntEnumeration";
		public override dynamic Realm => Data.Realm;

		public SelectAntEnumerationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

