using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ProfileEntityData")]
	public class ProfileEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Profile";
		public override dynamic Realm => Data.Realm;

		public ProfileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

