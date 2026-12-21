using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "DilationEntityData")]
	public class DilationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Dilation";
#if MASS_EFFECT
		public override dynamic Realm => Data.Realm;
#endif
		public override IEnumerable<ConnectionDesc> Events
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Activate", Direction.In),
				new ConnectionDesc("Deactivate", Direction.In)
			};
		}

		public DilationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
