using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DynamicEnlightenEntityData")]
	public class DynamicEnlightenEntity : EnlightenEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DynamicEnlighten";
		public override dynamic Realm => Data.Realm;

		public DynamicEnlightenEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

