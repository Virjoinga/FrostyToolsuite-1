using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StaticEnlightenEntityData")]
	public class StaticEnlightenEntity : EnlightenEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StaticEnlighten";
		public override dynamic Realm => Data.Realm;

		public StaticEnlightenEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

